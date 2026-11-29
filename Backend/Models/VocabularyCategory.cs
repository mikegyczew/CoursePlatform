namespace Backend.Models;

public class VocabularyCategory
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public required string Name { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<VocabularyItemCategory> ItemCategories { get; set; } = [];
}
