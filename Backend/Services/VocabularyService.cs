using Backend.Data;
using Backend.DTOs;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class VocabularyService
{
    private readonly CourseDbContext _db;

    public VocabularyService(CourseDbContext db)
    {
        _db = db;
    }

    public async Task<List<VocabularyCategoryDto>> GetCategoriesAsync(int userId)
    {
        return await _db.VocabularyCategories
            .AsNoTracking()
            .Where(category => category.UserId == userId)
            .OrderBy(category => category.Name)
            .Select(category => new VocabularyCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            })
            .ToListAsync();
    }

    public async Task<VocabularyCategoryDto?> CreateCategoryAsync(int userId, CreateVocabularyCategoryDto dto)
    {
        var name = dto.Name.Trim();
        if (string.IsNullOrWhiteSpace(name)) return null;

        var exists = await _db.VocabularyCategories.AnyAsync(category =>
            category.UserId == userId && category.Name.ToLower() == name.ToLower());
        if (exists) return null;

        var category = new VocabularyCategory
        {
            UserId = userId,
            Name = name,
            Description = dto.Description?.Trim()
        };
        _db.VocabularyCategories.Add(category);
        await _db.SaveChangesAsync();
        return new VocabularyCategoryDto { Id = category.Id, Name = category.Name, Description = category.Description };
    }

    public async Task<VocabularyCategoryDto?> UpdateCategoryAsync(int userId, int categoryId, UpdateVocabularyCategoryDto dto)
    {
        var category = await _db.VocabularyCategories
            .FirstOrDefaultAsync(value => value.Id == categoryId && value.UserId == userId);
        if (category is null || string.IsNullOrWhiteSpace(dto.Name)) return null;

        var name = dto.Name.Trim();
        var duplicate = await _db.VocabularyCategories.AnyAsync(value =>
            value.UserId == userId && value.Id != categoryId && value.Name.ToLower() == name.ToLower());
        if (duplicate) return null;

        category.Name = name;
        category.Description = dto.Description?.Trim();
        await _db.SaveChangesAsync();
        return new VocabularyCategoryDto { Id = category.Id, Name = category.Name, Description = category.Description };
    }

    public async Task<bool> DeleteCategoryAsync(int userId, int categoryId)
    {
        var category = await _db.VocabularyCategories
            .FirstOrDefaultAsync(value => value.Id == categoryId && value.UserId == userId);
        if (category is null) return false;
        _db.VocabularyCategories.Remove(category);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<VocabularyItemsPageDto> GetItemsPageAsync(
        int userId,
        int page,
        int pageSize,
        string? search,
        int? categoryId,
        string? status,
        string? level,
        string? sort)
    {
        var userItems = _db.VocabularyItems
            .AsNoTracking()
            .Where(item => item.UserId == userId);
        var now = DateTime.UtcNow;

        var summary = await userItems
            .GroupBy(_ => 1)
            .Select(group => new
            {
                TotalItems = group.Count(),
                DueItems = group.Count(item =>
                    item.Progress == null || item.Progress.NextReviewAt <= now),
                NewItems = group.Count(item =>
                    item.Progress == null || item.Progress.RepetitionCount == 0),
                MasteredItems = group.Count(item =>
                    item.Progress != null && item.Progress.MasteryLevel >= 4)
            })
            .SingleOrDefaultAsync();

        var filteredItems = userItems;
        if (!string.IsNullOrWhiteSpace(search))
        {
            var query = search.Trim().ToLowerInvariant();
            filteredItems = filteredItems.Where(item =>
                item.Word.ToLower().Contains(query) ||
                item.Translation.ToLower().Contains(query));
        }

        if (categoryId is not null)
        {
            filteredItems = filteredItems.Where(item =>
                item.ItemCategories.Any(link => link.VocabularyCategoryId == categoryId));
        }

        if (level is "A1" or "A2" or "B1" or "B2")
        {
            filteredItems = filteredItems.Where(item => item.CefrLevel == level);
        }

        filteredItems = status switch
        {
            "new" => filteredItems.Where(item =>
                item.Progress == null || item.Progress.RepetitionCount == 0),
            "due" => filteredItems.Where(item =>
                item.Progress == null || item.Progress.NextReviewAt <= now),
            "mastered" => filteredItems.Where(item =>
                item.Progress != null && item.Progress.MasteryLevel >= 4),
            _ => filteredItems
        };

        var totalCount = await filteredItems.CountAsync();
        var pageCount = Math.Max(1, (int)Math.Ceiling(totalCount / (double)Math.Clamp(pageSize, 1, 100)));
        page = Math.Clamp(page, 1, pageCount);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var orderedItems = sort == "mastery"
            ? filteredItems
                .OrderByDescending(item => item.Progress == null ? 0 : item.Progress.MasteryLevel)
                .ThenByDescending(item => item.CreatedAt)
            : filteredItems.OrderByDescending(item => item.CreatedAt);

        var items = await orderedItems
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(item => item.ItemCategories).ThenInclude(link => link.VocabularyCategory)
            .Include(item => item.Progress)
            .Select(item => MapItem(item))
            .ToListAsync();

        return new VocabularyItemsPageDto
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalItems = summary?.TotalItems ?? 0,
            DueItems = summary?.DueItems ?? 0,
            NewItems = summary?.NewItems ?? 0,
            MasteredItems = summary?.MasteredItems ?? 0
        };
    }

    public async Task<List<VocabularyItemDto>> GetStudyItemsAsync(int userId, string level)
    {
        return await _db.VocabularyItems
            .AsNoTracking()
            .Where(item => item.UserId == userId && item.CefrLevel == level)
            .Include(item => item.ItemCategories).ThenInclude(link => link.VocabularyCategory)
            .Include(item => item.Progress)
            .OrderBy(item => item.Progress == null ? DateTime.MinValue : item.Progress.NextReviewAt)
            .ThenBy(item => item.Id)
            .Select(item => MapItem(item))
            .ToListAsync();
    }

    public async Task<List<VocabularyItemDto>> GetDueItemsAsync(int userId, string? level)
    {
        var now = DateTime.UtcNow;
        var query = _db.VocabularyItems
            .AsNoTracking()
            .Where(item => item.UserId == userId &&
                (item.Progress == null || item.Progress.NextReviewAt <= now));

        if (level is "A1" or "A2" or "B1" or "B2")
        {
            query = query.Where(item => item.CefrLevel == level);
        }

        return await query
            .Include(item => item.ItemCategories).ThenInclude(link => link.VocabularyCategory)
            .Include(item => item.Progress)
            .OrderBy(item => item.Progress == null ? DateTime.MinValue : item.Progress.NextReviewAt)
            .ThenBy(item => item.Id)
            .Select(item => MapItem(item))
            .ToListAsync();
    }

    public async Task<VocabularyItemDto?> GetItemAsync(int userId, int itemId)
    {
        var item = await _db.VocabularyItems
            .AsNoTracking()
            .Include(value => value.ItemCategories).ThenInclude(link => link.VocabularyCategory)
            .Include(value => value.Progress)
            .FirstOrDefaultAsync(value => value.Id == itemId && value.UserId == userId);
        return item is null ? null : MapItem(item);
    }

    public async Task<VocabularyItemDto?> CreateItemAsync(int userId, CreateVocabularyItemDto dto)
    {
        var normalizedWord = Normalize(dto.Word);
        var normalizedTranslation = Normalize(dto.Translation);
        if (string.IsNullOrEmpty(normalizedWord) || string.IsNullOrEmpty(normalizedTranslation)) return null;

        var duplicate = await _db.VocabularyItems
            .Where(item =>
                item.UserId == userId &&
                item.Word.ToLower() == normalizedWord.ToLower())
            .Where(item =>
                dto.CategoryIds.Count == 0
                || item.ItemCategories.Any(link =>
                    dto.CategoryIds.Contains(link.VocabularyCategoryId)))
            .AnyAsync();
        if (duplicate) return null;

        var item = new VocabularyItem
        {
            UserId = userId,
            LanguageCode = "ko",
            Word = dto.Word.Trim(),
            Translation = dto.Translation.Trim(),
            Romanization = Clean(dto.Romanization),
            PartOfSpeech = Clean(dto.PartOfSpeech),
            ExampleSentence = Clean(dto.ExampleSentence),
            ExampleTranslation = Clean(dto.ExampleTranslation),
            Notes = Clean(dto.Notes),
            CefrLevel = NormalizeCefrLevel(dto.CefrLevel),
            Source = Clean(dto.Source),
            SourceReference = Clean(dto.SourceReference)
        };

        await AddCategoriesAsync(item, userId, dto.CategoryIds);
        item.Progress = new VocabularyProgress
        {
            UserId = userId,
            NextReviewAt = DateTime.UtcNow
        };
        _db.VocabularyItems.Add(item);
        await _db.SaveChangesAsync();

        return await GetItemAsync(userId, item.Id);
    }

    public async Task<List<VocabularyItemDto>> CreateItemsAsync(int userId, CreateVocabularyItemsDto dto)
    {
        var result = new List<VocabularyItemDto>();
        foreach (var itemDto in dto.Items)
        {
            var item = await CreateItemAsync(userId, itemDto);
            if (item is not null) result.Add(item);
        }
        return result;
    }

    public async Task<VocabularyItemDto?> UpdateItemAsync(int userId, int itemId, UpdateVocabularyItemDto dto)
    {
        var item = await _db.VocabularyItems
            .Include(value => value.ItemCategories)
            .FirstOrDefaultAsync(value => value.Id == itemId && value.UserId == userId);
        if (item is null) return null;

        if (string.IsNullOrWhiteSpace(dto.Word) || string.IsNullOrWhiteSpace(dto.Translation)) return null;

        item.Word = dto.Word.Trim();
        item.Translation = dto.Translation.Trim();
        item.Romanization = Clean(dto.Romanization);
        item.PartOfSpeech = Clean(dto.PartOfSpeech);
        item.ExampleSentence = Clean(dto.ExampleSentence);
        item.ExampleTranslation = Clean(dto.ExampleTranslation);
        item.Notes = Clean(dto.Notes);
        item.CefrLevel = NormalizeCefrLevel(dto.CefrLevel);
        item.Source = Clean(dto.Source);
        item.SourceReference = Clean(dto.SourceReference);
        item.UpdatedAt = DateTime.UtcNow;

        _db.VocabularyItemCategories.RemoveRange(item.ItemCategories);
        item.ItemCategories.Clear();
        await AddCategoriesAsync(item, userId, dto.CategoryIds);
        await _db.SaveChangesAsync();
        return await GetItemAsync(userId, item.Id);
    }

    public async Task<bool> DeleteItemAsync(int userId, int itemId)
    {
        var item = await _db.VocabularyItems.FirstOrDefaultAsync(value => value.Id == itemId && value.UserId == userId);
        if (item is null) return false;
        _db.VocabularyItems.Remove(item);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<int> CopyCategoryAsync(int userId, CopyVocabularyCategoryDto dto)
    {
        var sourceCategoryValid = await _db.VocabularyCategories
            .AnyAsync(category => category.Id == dto.SourceCategoryId && category.UserId == userId);
        var personalCategoryValid = await _db.VocabularyCategories
            .AnyAsync(category => category.Id == dto.PersonalCategoryId && category.UserId == userId);
        if (!sourceCategoryValid || !personalCategoryValid) return 0;

        var sourceItems = await _db.VocabularyItems
            .AsNoTracking()
            .Include(item => item.Progress)
            .Where(item => item.UserId == userId &&
                item.ItemCategories.Any(link => link.VocabularyCategoryId == dto.SourceCategoryId))
            .ToListAsync();

        var existingKeys = await _db.VocabularyItems
            .Where(item => item.UserId == userId)
            .Select(item => new { item.Word, item.Translation })
            .ToHashSetAsync();

        var copied = 0;
        foreach (var source in sourceItems)
        {
            var key = new { source.Word, source.Translation };
            if (existingKeys.Contains(key))
            {
                await BulkAssignCategoriesAsync(userId, new VocabularyBulkCategoriesDto
                {
                    ItemIds = [source.Id],
                    CategoryIds = [dto.PersonalCategoryId]
                });
                continue;
            }

            var copy = new VocabularyItem
            {
                UserId = userId,
                LanguageCode = source.LanguageCode,
                Word = source.Word,
                Translation = source.Translation,
                Romanization = source.Romanization,
                PartOfSpeech = source.PartOfSpeech,
                ExampleSentence = source.ExampleSentence,
                ExampleTranslation = source.ExampleTranslation,
                Notes = source.Notes,
                Source = source.Source,
                SourceReference = source.SourceReference,
                CefrLevel = source.CefrLevel
            };
            copy.ItemCategories.Add(new VocabularyItemCategory
            {
                VocabularyItem = copy,
                VocabularyCategoryId = dto.PersonalCategoryId
            });
            copy.Progress = new VocabularyProgress
            {
                UserId = userId,
                NextReviewAt = DateTime.UtcNow
            };
            _db.VocabularyItems.Add(copy);
            existingKeys.Add(key);
            copied++;
        }

        await _db.SaveChangesAsync();
        return copied;
    }

    public async Task<bool> ResetItemReviewsAsync(int userId, int itemId)
    {
        var progress = await _db.VocabularyProgress
            .FirstOrDefaultAsync(value => value.UserId == userId && value.VocabularyItemId == itemId);
        if (progress is null)
        {
            var itemExists = await _db.VocabularyItems
                .AnyAsync(item => item.Id == itemId && item.UserId == userId);
            return itemExists;
        }

        progress.RepetitionCount = 0;
        progress.ErrorCount = 0;
        progress.EasinessFactor = 2.5;
        progress.IntervalDays = 0;
        progress.NextReviewAt = DateTime.UtcNow;
        progress.LastReviewAt = null;
        progress.MasteryLevel = 0;

        await _db.VocabularyReviews
            .Where(review => review.UserId == userId && review.VocabularyItemId == itemId)
            .ExecuteDeleteAsync();
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<int> ResetAllReviewsAsync(int userId)
    {
        var count = await _db.VocabularyReviews
            .Where(review => review.UserId == userId)
            .ExecuteDeleteAsync();

        var progresses = await _db.VocabularyProgress
            .Where(progress => progress.UserId == userId)
            .ToListAsync();
        foreach (var progress in progresses)
        {
            progress.RepetitionCount = 0;
            progress.ErrorCount = 0;
            progress.EasinessFactor = 2.5;
            progress.IntervalDays = 0;
            progress.NextReviewAt = DateTime.UtcNow;
            progress.LastReviewAt = null;
            progress.MasteryLevel = 0;
        }
        await _db.SaveChangesAsync();
        return count;
    }

    public async Task<int> BulkDeleteItemsAsync(int userId, List<int> itemIds)
    {
        var items = await _db.VocabularyItems
            .Where(item => item.UserId == userId && itemIds.Contains(item.Id))
            .ToListAsync();
        _db.VocabularyItems.RemoveRange(items);
        await _db.SaveChangesAsync();
        return items.Count;
    }

    public async Task<bool> BulkAssignCategoriesAsync(int userId, VocabularyBulkCategoriesDto dto)
    {
        var itemIds = dto.ItemIds.Distinct().ToList();
        var categoryIds = dto.CategoryIds.Distinct().ToList();

        var validItemIds = await _db.VocabularyItems
            .Where(item => item.UserId == userId && itemIds.Contains(item.Id))
            .Select(item => item.Id)
            .ToListAsync();
        var validCategoryIds = await _db.VocabularyCategories
            .Where(category => category.UserId == userId && categoryIds.Contains(category.Id))
            .Select(category => category.Id)
            .ToListAsync();

        if (validItemIds.Count == 0 || validCategoryIds.Count == 0) return false;

        foreach (var itemId in validItemIds)
        {
            foreach (var categoryId in validCategoryIds)
            {
                var exists = await _db.VocabularyItemCategories.AnyAsync(link =>
                    link.VocabularyItemId == itemId && link.VocabularyCategoryId == categoryId);
                if (!exists)
                {
                    _db.VocabularyItemCategories.Add(new VocabularyItemCategory
                    {
                        VocabularyItemId = itemId,
                        VocabularyCategoryId = categoryId
                    });
                }
            }
        }
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<VocabularyProgressDto?> ReviewItemAsync(int userId, int itemId, int rating)
    {
        if (rating < 0 || rating > 3) return null;

        var progress = await _db.VocabularyProgress
            .Include(value => value.VocabularyItem)
            .FirstOrDefaultAsync(value =>
                value.UserId == userId && value.VocabularyItemId == itemId);
        if (progress is null) return null;

        var previousInterval = progress.IntervalDays;
        var wasCorrect = rating >= 2;

        if (rating == 0)
        {
            progress.RepetitionCount++;
            progress.ErrorCount++;
            progress.IntervalDays = 0;
            progress.EasinessFactor = Math.Max(1.3, progress.EasinessFactor - 0.20);
            progress.MasteryLevel = Math.Max(0, progress.MasteryLevel - 1);
        }
        else if (rating == 1)
        {
            progress.RepetitionCount++;
            progress.ErrorCount++;
            progress.IntervalDays = 1;
            progress.EasinessFactor = Math.Max(1.3, progress.EasinessFactor - 0.15);
            progress.MasteryLevel = Math.Max(0, progress.MasteryLevel - 1);
        }
        else
        {
            progress.RepetitionCount++;
            progress.EasinessFactor = Math.Clamp(progress.EasinessFactor + (rating == 3 ? 0.15 : 0.05), 1.3, 3.0);
            progress.IntervalDays = progress.RepetitionCount switch
            {
                1 => 1,
                2 => 3,
                _ => Math.Max(1, (int)Math.Round(progress.IntervalDays * progress.EasinessFactor))
            };
            progress.MasteryLevel = Math.Min(5, progress.MasteryLevel + 1);
        }

        progress.LastReviewAt = DateTime.UtcNow;
        progress.NextReviewAt = DateTime.UtcNow.AddDays(progress.IntervalDays);

        _db.VocabularyReviews.Add(new VocabularyReview
        {
            VocabularyItemId = itemId,
            UserId = userId,
            Rating = rating,
            WasCorrect = wasCorrect,
            PreviousInterval = previousInterval,
            NextInterval = progress.IntervalDays
        });

        await _db.SaveChangesAsync();
        return new VocabularyProgressDto
        {
            RepetitionCount = progress.RepetitionCount,
            ErrorCount = progress.ErrorCount,
            EasinessFactor = progress.EasinessFactor,
            IntervalDays = progress.IntervalDays,
            NextReviewAt = progress.NextReviewAt,
            LastReviewAt = progress.LastReviewAt,
            MasteryLevel = progress.MasteryLevel
        };
    }

    private async Task AddCategoriesAsync(VocabularyItem item, int userId, List<int> categoryIds)
    {
        var validIds = await _db.VocabularyCategories
            .Where(category => category.UserId == userId && categoryIds.Contains(category.Id))
            .Select(category => category.Id)
            .ToListAsync();

        foreach (var categoryId in validIds.Distinct())
        {
            item.ItemCategories.Add(new VocabularyItemCategory
            {
                VocabularyItem = item,
                VocabularyCategoryId = categoryId
            });
        }
    }

    private static VocabularyItemDto MapItem(VocabularyItem item)
    {
        return new VocabularyItemDto
        {
            Id = item.Id,
            LanguageCode = item.LanguageCode,
            Word = item.Word,
            Translation = item.Translation,
            Romanization = item.Romanization,
            PartOfSpeech = item.PartOfSpeech,
            ExampleSentence = item.ExampleSentence,
            ExampleTranslation = item.ExampleTranslation,
            Notes = item.Notes,
            CefrLevel = item.CefrLevel,
            Source = item.Source,
            SourceReference = item.SourceReference,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            Categories = item.ItemCategories.Select(link => new VocabularyCategoryDto
            {
                Id = link.VocabularyCategory.Id,
                Name = link.VocabularyCategory.Name,
                Description = link.VocabularyCategory.Description
            }).ToList(),
            Progress = item.Progress is null
                ? new VocabularyProgressDto()
                : new VocabularyProgressDto
                {
                    RepetitionCount = item.Progress.RepetitionCount,
                    ErrorCount = item.Progress.ErrorCount,
                    EasinessFactor = item.Progress.EasinessFactor,
                    IntervalDays = item.Progress.IntervalDays,
                    NextReviewAt = item.Progress.NextReviewAt,
                    LastReviewAt = item.Progress.LastReviewAt,
                    MasteryLevel = item.Progress.MasteryLevel
                }
        };
    }

    private static string? NormalizeCefrLevel(string? level)
    {
        if (string.IsNullOrWhiteSpace(level)) return null;
        return level.Trim().ToUpperInvariant() switch
        {
            "A1" or "A2" or "B1" or "B2" => level.Trim().ToUpperInvariant(),
            _ => null
        };
    }

    private static string Normalize(string value) => value.Trim();
    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
