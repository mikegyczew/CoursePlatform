namespace Backend.Models;

public class VocabularyProgress
{
    public int Id { get; set; }
    public int VocabularyItemId { get; set; }
    public VocabularyItem VocabularyItem { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int RepetitionCount { get; set; }
    public int ErrorCount { get; set; }
    public double EasinessFactor { get; set; } = 2.5;
    public int IntervalDays { get; set; }
    public DateTime NextReviewAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastReviewAt { get; set; }
    public int MasteryLevel { get; set; }
}
