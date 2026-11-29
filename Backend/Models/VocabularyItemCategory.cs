namespace Backend.Models;

public class VocabularyItemCategory
{
    public int VocabularyItemId { get; set; }
    public VocabularyItem VocabularyItem { get; set; } = null!;
    public int VocabularyCategoryId { get; set; }
    public VocabularyCategory VocabularyCategory { get; set; } = null!;
}
