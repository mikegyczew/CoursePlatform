using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(CourseDbContext db)
    {
        if (!await db.Courses.AnyAsync())
        {
            var course = new Course
            {
                Title = "Podstawy programowania w C#",
                Description = "Kurs demonstracyjny platformy CoursePlatform.",
                Category = "Programowanie",
                ImageUrl = null
            };

            course.Lessons.Add(new Lesson
            {
                Title = "Pierwszy program w C#",
                Description = "Wprowadzenie do tworzenia aplikacji w C#.",
                Content = """
                Witaj w CoursePlatform!

                W tej lekcji poznasz podstawy języka C#,
                strukturę programu oraz metodę Main.
                """,
                Order = 1
            });

            db.Courses.Add(course);
        }

        if (!await db.Users.AnyAsync())
        {
            db.Users.Add(new User
            {
                Email = "demo@courseplatform.local",
                Name = "Demo User",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                    "CoursePlatformDemo123!"
                ),
                EmailConfirmed = true
            });
        }

        await db.SaveChangesAsync();

        await EnsureKoreanCourseAsync(db);
        await SeedKoreanVocabularyForAllUsersAsync(db);
    }

    private static async Task EnsureKoreanCourseAsync(CourseDbContext db)
    {
        var koreanCourse = await db.Courses
            .SingleOrDefaultAsync(course => course.Title == "Korean – Personal Vocabulary");
        if (koreanCourse is not null)
        {
            return;
        }

        db.Courses.Add(new Course
        {
            Title = "Korean – Personal Vocabulary",
            Description = "Osobisty kurs koreańskiego oparty na słowach i zwrotach do codziennych powtórek.",
            Category = "Języki",
            ImageUrl = null
        });
        await db.SaveChangesAsync();
    }

    private static async Task SeedKoreanVocabularyForAllUsersAsync(CourseDbContext db)
    {
        var users = await db.Users.ToListAsync();
        if (users.Count == 0)
        {
            return;
        }

        var seedRoot = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData");
        if (!Directory.Exists(seedRoot))
        {
            seedRoot = Path.Combine(Directory.GetCurrentDirectory(), "Backend", "Data", "SeedData");
        }

        foreach (var user in users)
        {
            await SeedUserKoreanVocabularyAsync(db, user.Id);
        }

        await db.SaveChangesAsync();
    }

    public static async Task SeedUserKoreanVocabularyAsync(CourseDbContext db, int userId)
    {
        var existingPhraseItems = await db.VocabularyItems
            .Where(item =>
                item.UserId == userId &&
                item.SourceReference == "KoreanBasicPhrases.csv")
            .ToListAsync();
        if (existingPhraseItems.Count > 0)
        {
            db.VocabularyItems.RemoveRange(existingPhraseItems);
            await db.SaveChangesAsync();
        }

        var seedRoot = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData");
        if (!Directory.Exists(seedRoot))
        {
            seedRoot = Path.Combine(Directory.GetCurrentDirectory(), "Backend", "Data", "SeedData");
        }

        var categories = new Dictionary<string, VocabularyCategory>
        {
            ["Podstawowe słowa"] = await GetOrCreateCategoryAsync(
                db,
                userId,
                "Podstawowe słowa",
                "Najczęściej używane podstawowe słowa koreańskie z tłumaczeniem angielskim."),
            ["Podstawowe zwroty"] = await GetOrCreateCategoryAsync(
                db,
                userId,
                "Podstawowe zwroty",
                "Podstawowe zwroty i proste zdania koreańsko-angielskie.")
        };

        await SeedCsvAsync(
            db,
            userId,
            categories["Podstawowe słowa"],
            Path.Combine(seedRoot, "KoreanBasicWords.csv"));
        await db.SaveChangesAsync();

        await SeedCsvAsync(
            db,
            userId,
            categories["Podstawowe zwroty"],
            Path.Combine(seedRoot, "KoreanBasicPhrases.csv"));
        await db.SaveChangesAsync();
    }

    private static List<string> ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var current = new System.Text.StringBuilder();
        var inQuotes = false;

        for (var index = 0; index < line.Length; index++)
        {
            var character = line[index];
            if (character == '"')
            {
                if (inQuotes && index + 1 < line.Length && line[index + 1] == '"')
                {
                    current.Append('"');
                    index++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (character == ',' && !inQuotes)
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(character);
            }
        }

        fields.Add(current.ToString());
        return fields;
    }

    private static async Task<VocabularyCategory> GetOrCreateCategoryAsync(
        CourseDbContext db,
        int userId,
        string name,
        string description)
    {
        var category = await db.VocabularyCategories
            .SingleOrDefaultAsync(value => value.UserId == userId && value.Name == name);
        if (category is not null)
        {
            return category;
        }

        category = new VocabularyCategory
        {
            UserId = userId,
            Name = name,
            Description = description
        };
        db.VocabularyCategories.Add(category);
        await db.SaveChangesAsync();
        return category;
    }

    private static async Task SeedCsvAsync(
        CourseDbContext db,
        int userId,
        VocabularyCategory category,
        string csvPath)
    {
        if (!File.Exists(csvPath))
        {
            return;
        }

        var sourceReference = Path.GetFileName(csvPath);
        var existingWords = await db.VocabularyItems
            .Where(item => item.UserId == userId && item.SourceReference == sourceReference)
            .Select(item => item.Word)
            .ToHashSetAsync();

        using var reader = new StreamReader(csvPath);
        var header = await reader.ReadLineAsync();
        if (string.IsNullOrWhiteSpace(header))
        {
            return;
        }

        while (await reader.ReadLineAsync() is { } line)
        {
            var fields = ParseCsvLine(line);
            if (fields.Count < 2)
            {
                continue;
            }

            var korean = fields[0].Trim();
            var english = fields[1].Trim();
            if (korean.Length == 0 || english.Length == 0 || existingWords.Contains(korean))
            {
                continue;
            }

            var item = new VocabularyItem
            {
                UserId = userId,
                LanguageCode = "ko",
                Word = korean,
                Translation = english,
                Source = "English-Korean seed",
                SourceReference = sourceReference
            };
            item.ItemCategories.Add(new VocabularyItemCategory
            {
                VocabularyItem = item,
                VocabularyCategory = category
            });
            item.Progress = new VocabularyProgress
            {
                UserId = userId,
                NextReviewAt = DateTime.UtcNow
            };

            db.VocabularyItems.Add(item);
            existingWords.Add(korean);
        }
    }
}
