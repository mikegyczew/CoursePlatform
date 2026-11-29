using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs;

public class CreateVocabularyItemDto
{
    [Required, MaxLength(200)]
    public string Word { get; set; } = string.Empty;
    [Required, MaxLength(500)]
    public string Translation { get; set; } = string.Empty;
    [MaxLength(200)] public string? Romanization { get; set; }
    [MaxLength(100)] public string? PartOfSpeech { get; set; }
    [MaxLength(1000)] public string? ExampleSentence { get; set; }
    [MaxLength(1000)] public string? ExampleTranslation { get; set; }
    [MaxLength(2000)] public string? Notes { get; set; }
    [MaxLength(2)] public string? CefrLevel { get; set; }
    [MaxLength(100)] public string? Source { get; set; }
    [MaxLength(500)] public string? SourceReference { get; set; }
    public List<int> CategoryIds { get; set; } = [];
}

public class CreateVocabularyItemsDto
{
    [Required, MinLength(1), MaxLength(500)]
    public List<CreateVocabularyItemDto> Items { get; set; } = [];
}

public class UpdateVocabularyItemDto : CreateVocabularyItemDto
{
}

public class VocabularyCategoryDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
}

public class CreateVocabularyCategoryDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(500)] public string? Description { get; set; }
}

public class UpdateVocabularyCategoryDto : CreateVocabularyCategoryDto
{
}

public class VocabularySpeechDto
{
    [Required, MaxLength(500)]
    public string Text { get; set; } = string.Empty;
}

public class VocabularyEnrichmentRequestDto
{
    [Required, MaxLength(200)]
    public string Word { get; set; } = string.Empty;
}

public class VocabularyEnrichmentDto
{
    public string? Translation { get; set; }
    public string? Romanization { get; set; }
    public string? PartOfSpeech { get; set; }
    public string? ExampleSentence { get; set; }
    public string? ExampleTranslation { get; set; }
    public List<string> Categories { get; set; } = [];
    public string? Explanation { get; set; }
}

public class VocabularyItemDto
{
    public int Id { get; set; }
    public string LanguageCode { get; set; } = "ko";
    public required string Word { get; set; }
    public required string Translation { get; set; }
    public string? Romanization { get; set; }
    public string? PartOfSpeech { get; set; }
    public string? ExampleSentence { get; set; }
    public string? ExampleTranslation { get; set; }
    public string? Notes { get; set; }
    public string? CefrLevel { get; set; }
    public string? Source { get; set; }
    public string? SourceReference { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<VocabularyCategoryDto> Categories { get; set; } = [];
    public VocabularyProgressDto Progress { get; set; } = new();
}

public class VocabularyItemsPageDto
{
    public List<VocabularyItemDto> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalItems { get; set; }
    public int DueItems { get; set; }
    public int NewItems { get; set; }
    public int MasteredItems { get; set; }
}

public class VocabularyProgressDto
{
    public int RepetitionCount { get; set; }
    public int ErrorCount { get; set; }
    public double EasinessFactor { get; set; } = 2.5;
    public int IntervalDays { get; set; }
    public DateTime NextReviewAt { get; set; }
    public DateTime? LastReviewAt { get; set; }
    public int MasteryLevel { get; set; }
}

public class CopyVocabularyCategoryDto
{
    [Required]
    public int SourceCategoryId { get; set; }
    [Required]
    public int PersonalCategoryId { get; set; }
}

public class VocabularyIdsDto
{
    [Required, MinLength(1)]
    public List<int> ItemIds { get; set; } = [];
}

public class VocabularyReviewDto
{
    [Range(0, 3)]
    public int Rating { get; set; }
}

public class VocabularyBulkCategoriesDto
{
    [Required, MinLength(1)]
    public List<int> ItemIds { get; set; } = [];
    [Required, MinLength(1)]
    public List<int> CategoryIds { get; set; } = [];
}
