using System.Diagnostics;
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

    public VocabularyController(
        VocabularyService service,
        IVocabularyEnrichmentProvider enrichmentProvider)
    {
        _service = service;
        _enrichmentProvider = enrichmentProvider;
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

        var outputPath = Path.Combine(Path.GetTempPath(), $"courseplatform-tts-{Guid.NewGuid():N}.mp3");
        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "python3",
                    RedirectStandardError = true,
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            process.StartInfo.ArgumentList.Add("-m");
            process.StartInfo.ArgumentList.Add("edge_tts");
            process.StartInfo.ArgumentList.Add("--voice");
            process.StartInfo.ArgumentList.Add("ko-KR-SunHiNeural");
            process.StartInfo.ArgumentList.Add("--rate=-5%");
            process.StartInfo.ArgumentList.Add("--text");
            process.StartInfo.ArgumentList.Add(text);
            process.StartInfo.ArgumentList.Add("--write-media");
            process.StartInfo.ArgumentList.Add(outputPath);

            process.Start();
            await process.WaitForExitAsync(cancellationToken);

            if (process.ExitCode != 0 || !System.IO.File.Exists(outputPath))
            {
                var error = await process.StandardError.ReadToEndAsync(cancellationToken);
                return StatusCode(StatusCodes.Status502BadGateway,
                    string.IsNullOrWhiteSpace(error)
                        ? "Nie udało się wygenerować wymowy."
                        : "Nie udało się wygenerować wymowy: " + error);
            }

            var bytes = await System.IO.File.ReadAllBytesAsync(outputPath, cancellationToken);
            return File(bytes, "audio/mpeg");
        }
        finally
        {
            if (System.IO.File.Exists(outputPath))
            {
                System.IO.File.Delete(outputPath);
            }
        }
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
    public async Task<ActionResult<VocabularyItemsPageDto>> GetItems(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 100,
        [FromQuery] string? search = null,
        [FromQuery] int? categoryId = null,
        [FromQuery] string? status = null,
        [FromQuery] string? level = null,
        [FromQuery] string? sort = null)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        if (page < 1 || pageSize < 1 || categoryId is < 1) return BadRequest();

        var normalizedStatus = status?.Trim().ToLowerInvariant();
        if (normalizedStatus is not (null or "" or "new" or "due" or "mastered"))
        {
            return BadRequest("Nieprawidłowy filtr statusu.");
        }

        var normalizedLevel = level?.Trim().ToUpperInvariant();
        return Ok(await _service.GetItemsPageAsync(
            userId.Value,
            page,
            pageSize,
            search,
            categoryId,
            normalizedStatus,
            normalizedLevel,
            sort?.Trim().ToLowerInvariant()));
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
    public async Task<ActionResult<List<VocabularyItemDto>>> GetDue([FromQuery] string? level = null)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var normalizedLevel = level?.Trim().ToUpperInvariant();
        return Ok(await _service.GetDueItemsAsync(userId.Value, normalizedLevel));
    }

    [HttpGet("study")]
    public async Task<ActionResult<List<VocabularyItemDto>>> GetStudyItems([FromQuery] string level = "A1")
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var normalizedLevel = level.Trim().ToUpperInvariant();
        if (normalizedLevel is not ("A1" or "A2" or "B1" or "B2"))
        {
            return BadRequest("Nieprawidłowy poziom CEFR.");
        }
        return Ok(await _service.GetStudyItemsAsync(userId.Value, normalizedLevel));
    }

    [HttpPost("items/{itemId:int}/review")]
    public async Task<ActionResult<VocabularyProgressDto>> ReviewItem(int itemId, VocabularyReviewDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var progress = await _service.ReviewItemAsync(userId.Value, itemId, dto.Rating);
        return progress is null ? NotFound() : Ok(progress);
    }

    [HttpPost("items/copy-category")]
    public async Task<IActionResult> CopyCategory(CopyVocabularyCategoryDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var copied = await _service.CopyCategoryAsync(userId.Value, dto);
        return Ok(new { copied });
    }

    [HttpPost("reviews/reset")]
    public async Task<IActionResult> ResetAllReviews()
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var deleted = await _service.ResetAllReviewsAsync(userId.Value);
        return Ok(new { deleted });
    }

    [HttpPost("items/{itemId:int}/reviews/reset")]
    public async Task<IActionResult> ResetItemReviews(int itemId)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        return await _service.ResetItemReviewsAsync(userId.Value, itemId)
            ? NoContent()
            : NotFound();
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
