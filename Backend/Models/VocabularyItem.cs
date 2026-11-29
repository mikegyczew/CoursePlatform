namespace Backend.Models;

public class VocabularyItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public required string LanguageCode { get; set; } = "ko";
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
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<VocabularyItemCategory> ItemCategories { get; set; } = [];
    public VocabularyProgress? Progress { get; set; }
}
