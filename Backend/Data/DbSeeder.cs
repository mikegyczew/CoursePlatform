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
                "Podstawowe zwroty i proste zdania koreańsko-angielskie."),
            ["Restauracja"] = await GetOrCreateCategoryAsync(db, userId, "Restauracja", "Jedzenie, zamawianie i miejsce przy stole."),
            ["Praca"] = await GetOrCreateCategoryAsync(db, userId, "Praca", "Praca, zajęcia zawodowe i firma."),
            ["Dom"] = await GetOrCreateCategoryAsync(db, userId, "Dom", "Dom, mieszkanie i codzienne czynności."),
            ["Rodzina"] = await GetOrCreateCategoryAsync(db, userId, "Rodzina", "Rodzina i relacje bliskie."),
            ["Ludzie"] = await GetOrCreateCategoryAsync(db, userId, "Ludzie", "Osoby i cechy ludzi."),
            ["Zdrowie"] = await GetOrCreateCategoryAsync(db, userId, "Zdrowie", "Zdrowie, ciało i lekarstwa."),
            ["Zakupy"] = await GetOrCreateCategoryAsync(db, userId, "Zakupy", "Sklepy, ceny i zakupione rzeczy."),
            ["Transport"] = await GetOrCreateCategoryAsync(db, userId, "Transport", "Transport publiczny, podróże i kierunki."),
            ["Kolory"] = await GetOrCreateCategoryAsync(db, userId, "Kolory", "Nazwy kolorów."),
            ["Zwierzęta"] = await GetOrCreateCategoryAsync(db, userId, "Zwierzęta", "Nazwy zwierząt."),
            ["Czas"] = await GetOrCreateCategoryAsync(db, userId, "Czas", "Dni tygodnia, godziny i daty."),
            ["Liczby"] = await GetOrCreateCategoryAsync(db, userId, "Liczby", "Liczenie i liczebniki."),
            ["Czasowniki"] = await GetOrCreateCategoryAsync(db, userId, "Czasowniki", "Wyrażenia oznaczające czynności."),
            ["Przymiotniki"] = await GetOrCreateCategoryAsync(db, userId, "Przymiotniki", "Wyrażenia opisujące cechy."),
            ["Miejsca"] = await GetOrCreateCategoryAsync(db, userId, "Miejsca", "Miasta, budynki i lokalizacje."),
            ["Inne"] = await GetOrCreateCategoryAsync(db, userId, "Inne", "Pozostałe podstawowe słownictwo.")
        };

        await SeedCsvAsync(
            db,
            userId,
            categories["Podstawowe słowa"],
            Path.Combine(seedRoot, "KoreanBasicWords.csv"),
            categories);
        await db.SaveChangesAsync();

        await SeedCsvAsync(
            db,
            userId,
            categories["Podstawowe zwroty"],
            Path.Combine(seedRoot, "KoreanBasicPhrases.csv"),
            categories);
        await db.SaveChangesAsync();
    }

    private static VocabularyCategory GetTopicCategory(
        string english,
        string korean,
        string csvPath,
        Dictionary<string, VocabularyCategory> categories)
    {
        if (Path.GetFileName(csvPath) == "KoreanBasicPhrases.csv")
        {
            return categories["Podstawowe zwroty"];
        }

        var text = $"{english} {korean}".ToLowerInvariant();
        if (ContainsAny(text, "restaurant", "food", "eat", "rice", "bread", "coffee", "drink", "chicken", "meal", "식당", "밥", "음식", "먹")) return categories["Restauracja"];
        if (ContainsAny(text, "work", "job", "office", "company", "teacher", "employee", "일", "직장", "회사", "선생")) return categories["Praca"];
        if (ContainsAny(text, "house", "home", "room", "bed", "table", "door", "집", "방", "침대", "문")) return categories["Dom"];
        if (ContainsAny(text, "family", "mother", "father", "sister", "brother", "parent", "baby", "가족", "엄마", "아빠", "언니", "형")) return categories["Rodzina"];
        if (ContainsAny(text, "person", "people", "man", "woman", "friend", "사람", "친구", "남자", "여자")) return categories["Ludzie"];
        if (ContainsAny(text, "health", "doctor", "hospital", "pain", "body", "medicine", "병원", "약", "아프", "몸")) return categories["Zdrowie"];
        if (ContainsAny(text, "shop", "store", "price", "buy", "shopping", "가게", "쇼핑", "구매", "가격")) return categories["Zakupy"];
        if (ContainsAny(text, "bus", "train", "car", "airport", "station", "travel", "버스", "지하철", "차", "기차", "여행")) return categories["Transport"];
        if (ContainsAny(text, "red", "blue", "green", "yellow", "black", "white", "color", "빨강", "파랑", "초록", "노랑", "검정", "하양", "색")) return categories["Kolory"];
        if (ContainsAny(text, "dog", "cat", "animal", "bird", "fish", "개", "고양이", "새", "물고기", "동물")) return categories["Zwierzęta"];
        if (ContainsAny(text, "today", "tomday", "tomorrow", "monday", "tuesday", "wednesday", "thursday", "friday", "week", "month", "year", "hour", "오늘", "내일", "월요일", "화요일", "수요일", "목요일", "금요일", "시간", "요일")) return categories["Czas"];
        if (ContainsAny(text, "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "number", "하나", "둘", "셋", "넷", "다섯", "숫자")) return categories["Liczby"];
        if (ContainsAny(text, "place", "city", "street", "park", "school", "museum", "airport", "학교", "도시", "거리", "공원", "장소")) return categories["Miejsca"];
        if (ContainsAny(text, "go", "come", "eat", "drink", "sleep", "walk", "run", "read", "write", "see", "hear", "learn", "하다", "가다", "오다", "보다", "듣다", "읽다", "쓰다", "자다")) return categories["Czasowniki"];
        if (ContainsAny(text, "good", "bad", "big", "small", "happy", "sad", "beautiful", "strong", "weak", "좋다", "나쁘다", "크다", "작다", "행복", "슬프", "예쁘")) return categories["Przymiotniki"];
        return categories["Inne"];
    }

    private static bool ContainsAny(string text, params string[] terms)
    {
        return terms.Any(term => text.Contains(term, StringComparison.OrdinalIgnoreCase));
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
        string csvPath,
        Dictionary<string, VocabularyCategory>? topicCategories = null)
    {
        if (!File.Exists(csvPath))
        {
            return;
        }

        var sourceReference = Path.GetFileName(csvPath);
        var existingItems = await db.VocabularyItems
            .Include(item => item.ItemCategories)
            .Where(item => item.UserId == userId && item.SourceReference == sourceReference)
            .ToDictionaryAsync(item => item.Word);

        using var reader = new StreamReader(csvPath);
        var header = await reader.ReadLineAsync();
        if (string.IsNullOrWhiteSpace(header))
        {
            return;
        }

        var rowIndex = 0;
        while (await reader.ReadLineAsync() is { } line)
        {
            rowIndex++;
            var fields = ParseCsvLine(line);
            if (fields.Count < 2)
            {
                continue;
            }

            var korean = fields[0].Trim();
            var english = fields[1].Trim();
            if (korean.Length == 0 || english.Length == 0)
            {
                continue;
            }

            var cefrLevel = rowIndex switch
            {
                <= 500 => "A1",
                <= 1000 => "A2",
                <= 1500 => "B1",
                _ => "B2"
            };

            if (existingItems.TryGetValue(korean, out var existingItem))
            {
                existingItem.CefrLevel = cefrLevel;
                if (topicCategories is not null)
                {
                    var topicCategory = GetTopicCategory(english, korean, csvPath, topicCategories);
                    if (!existingItem.ItemCategories.Any(link => link.VocabularyCategoryId == topicCategory.Id))
                    {
                        existingItem.ItemCategories.Add(new VocabularyItemCategory
                        {
                            VocabularyItem = existingItem,
                            VocabularyCategory = topicCategory
                        });
                    }
                }
                continue;
            }

            var item = new VocabularyItem
            {
                UserId = userId,
                LanguageCode = "ko",
                Word = korean,
                Translation = english,
                CefrLevel = cefrLevel,
                Source = "English-Korean seed",
                SourceReference = sourceReference
            };
            item.ItemCategories.Add(new VocabularyItemCategory
            {
                VocabularyItem = item,
                VocabularyCategory = category
            });
            if (topicCategories is not null)
            {
                var topicCategory = GetTopicCategory(english, korean, csvPath, topicCategories);
                if (topicCategory.Id != category.Id)
                {
                    item.ItemCategories.Add(new VocabularyItemCategory
                    {
                        VocabularyItem = item,
                        VocabularyCategory = topicCategory
                    });
                }
            }
            item.Progress = new VocabularyProgress
            {
                UserId = userId,
                NextReviewAt = DateTime.UtcNow
            };

            db.VocabularyItems.Add(item);
            existingItems[korean] = item;
        }
    }
}
