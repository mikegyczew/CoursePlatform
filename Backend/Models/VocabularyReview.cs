namespace Backend.Models;

public class VocabularyReview
{
    public int Id { get; set; }
    public int VocabularyItemId { get; set; }
    public VocabularyItem VocabularyItem { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;
    public int Rating { get; set; }
    public bool WasCorrect { get; set; }
    public int PreviousInterval { get; set; }
    public int NextInterval { get; set; }
}
