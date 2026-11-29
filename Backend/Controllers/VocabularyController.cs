using System.IdentityModel.Tokens.Jwt;
using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Authorize]
[Route("api/vocabulary")]
public class VocabularyController : ControllerBase
{
    private readonly VocabularyService _service;
    private readonly IVocabularyEnrichmentProvider _enrichmentProvider;
    private readonly IHttpClientFactory _httpClientFactory;

    public VocabularyController(
        VocabularyService service,
        IVocabularyEnrichmentProvider enrichmentProvider,
        IHttpClientFactory httpClientFactory)
    {
        _service = service;
        _enrichmentProvider = enrichmentProvider;
        _httpClientFactory = httpClientFactory;
    }

    [HttpPost("enrich")]
    public async Task<ActionResult<VocabularyEnrichmentDto>> Enrich(
        VocabularyEnrichmentRequestDto dto,
        CancellationToken cancellationToken)
    {
        if (GetUserId() is null) return Unauthorized();
        var result = await _enrichmentProvider.EnrichAsync(dto, cancellationToken);
        return Ok(result);
    }

    [HttpPost("speech")]
    [Produces("audio/mpeg")]
    public async Task<IActionResult> Speech(
        VocabularySpeechDto dto,
        CancellationToken cancellationToken)
    {
        if (GetUserId() is null) return Unauthorized();

        var text = dto.Text.Trim();
        if (text.Length == 0) return BadRequest("Tekst wymowy jest wymagany.");

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (compatible; CoursePlatform/1.0)"
        );

        var url = "https://translate.google.com/translate_tts"
            + "?ie=UTF-8&client=tw-ob&tl=ko&ttsspeed=0.8"
            + "&q=" + Uri.EscapeDataString(text);

        using var response = await client.GetAsync(url, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode, "Nie udało się pobrać wymowy.");
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        return File(bytes, "audio/mpeg");
    }

    [HttpGet("categories")]
    public async Task<ActionResult<List<VocabularyCategoryDto>>> GetCategories()
    {
        var userId = GetUserId();
        return userId is null ? Unauthorized() : Ok(await _service.GetCategoriesAsync(userId.Value));
    }

    [HttpPost("categories")]
    public async Task<ActionResult<VocabularyCategoryDto>> CreateCategory(CreateVocabularyCategoryDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var category = await _service.CreateCategoryAsync(userId.Value, dto);
        return category is null ? Conflict("Kategoria o tej nazwie już istnieje.") : Created($"/api/vocabulary/categories/{category.Id}", category);
    }

    [HttpPut("categories/{categoryId:int}")]
    public async Task<ActionResult<VocabularyCategoryDto>> UpdateCategory(int categoryId, UpdateVocabularyCategoryDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var category = await _service.UpdateCategoryAsync(userId.Value, categoryId, dto);
        return category is null ? NotFound() : Ok(category);
    }

    [HttpDelete("categories/{categoryId:int}")]
    public async Task<IActionResult> DeleteCategory(int categoryId)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        return await _service.DeleteCategoryAsync(userId.Value, categoryId) ? NoContent() : NotFound();
    }

    [HttpGet("items")]
    public async Task<ActionResult<List<VocabularyItemDto>>> GetItems()
    {
        var userId = GetUserId();
        return userId is null ? Unauthorized() : Ok(await _service.GetItemsAsync(userId.Value));
    }

    [HttpGet("items/{itemId:int}")]
    public async Task<ActionResult<VocabularyItemDto>> GetItem(int itemId)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var item = await _service.GetItemAsync(userId.Value, itemId);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("items")]
    public async Task<ActionResult<VocabularyItemDto>> CreateItem(CreateVocabularyItemDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var item = await _service.CreateItemAsync(userId.Value, dto);
        if (item is null) return Conflict("Słowo jest niepoprawne lub już istnieje w Twoim słownictwie.");
        return Created($"/api/vocabulary/items/{item.Id}", item);
    }

    [HttpPost("items/bulk")]
    public async Task<ActionResult<List<VocabularyItemDto>>> CreateItems(CreateVocabularyItemsDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        return Ok(await _service.CreateItemsAsync(userId.Value, dto));
    }

    [HttpPut("items/{itemId:int}")]
    public async Task<ActionResult<VocabularyItemDto>> UpdateItem(int itemId, UpdateVocabularyItemDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var item = await _service.UpdateItemAsync(userId.Value, itemId, dto);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpDelete("items/{itemId:int}")]
    public async Task<IActionResult> DeleteItem(int itemId)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        return await _service.DeleteItemAsync(userId.Value, itemId) ? NoContent() : NotFound();
    }

    [HttpGet("due")]
    public async Task<ActionResult<List<VocabularyItemDto>>> GetDue()
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var items = await _service.GetItemsAsync(userId.Value);
        var now = DateTime.UtcNow;
        return Ok(items.Where(item => item.Progress.NextReviewAt <= now).ToList());
    }

    [HttpPost("items/{itemId:int}/review")]
    public async Task<ActionResult<VocabularyProgressDto>> ReviewItem(int itemId, VocabularyReviewDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var progress = await _service.ReviewItemAsync(userId.Value, itemId, dto.Rating);
        return progress is null ? NotFound() : Ok(progress);
    }

    [HttpPost("items/bulk/delete")]
    public async Task<IActionResult> BulkDeleteItems(VocabularyIdsDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var deleted = await _service.BulkDeleteItemsAsync(userId.Value, dto.ItemIds);
        return Ok(new { deleted });
    }

    [HttpPost("items/bulk/categories")]
    public async Task<IActionResult> BulkAssignCategories(VocabularyBulkCategoriesDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        return await _service.BulkAssignCategoriesAsync(userId.Value, dto)
            ? NoContent()
            : BadRequest("Nie znaleziono wskazanych słówek lub kategorii.");
    }

    private int? GetUserId()
    {
        var claim = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return int.TryParse(claim, out var userId) ? userId : null;
    }
}
