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
        await EnsureMathCoursesAsync(db);
        await SeedKoreanVocabularyForAllUsersAsync(db);
    }

    private static async Task EnsureMathCoursesAsync(CourseDbContext db)
    {
        var grades = new[]
        {
            (Grade: 1, Lessons: new[]
            {
                ("Liczenie i porównywanie", "Liczenie od 1 do 20, porządkowanie liczb oraz porównywanie zbiorów: mniej, więcej i tyle samo.", "Policz 5 jabłek i 3 gruszki. Jabłek jest o 2 więcej."),
                ("Dodawanie w zakresie 20", "Dodawanie liczb, rozkładanie na składniki i liczenie na osi liczbowej.", "7 + 6 = 13, ponieważ 7 + 3 = 10, a potem 10 + 3 = 13."),
                ("Odejmowanie w zakresie 20", "Odejmowanie liczb i sprawdzanie wyniku dodawaniem.", "15 − 8 = 7, bo 7 + 8 = 15."),
                ("Pieniądze", "Rozpoznawanie monet i banknotów oraz obliczanie wartości i reszty.", "2 zł + 5 zł = 7 zł."),
                ("Czas i zegar", "Odczytywanie pełnych godzin i porównywanie czynności odbywających się krócej lub dłużej.", "Wskazówki: godzinna na 3, minutowa na 12 oznaczają 3:00."),
                ("Kształty", "Koło, kwadrat, prostokąt i trójkąt: wierzchołki i boki.", "Kwadrat ma 4 równe boki i 4 wierzchołki."),
                ("Kierunki i położenie", "Nad, pod, obok, przed, za, prawo i lewo.", "Przedmiot po prawej stronie znajduje się w kierunku prawej ręki."),
                ("Mierzenie", "Mierzenie długości w centymetrach i porównywanie ciężaru.", "Ołówek ma 14 cm, jeśli linijkę ustawimy od zera."),
                ("Symetria i rytmy", "Łączenie w pary, rozpoznawanie powtórzeń i osi symetrii.", "Motyl ma symetrycznie ułożone skrzydła po obu stronach środka."),
                ("Zadania z treścią", "Wyszukiwanie danych, dobieranie działania i pełna odpowiedź.", "9 + 4 = 13: w pudełku jest 13 kredek.")
            }),
            (Grade: 2, Lessons: new[]
            {
                ("Dodawanie i odejmowanie do 100", "Obliczenia dwucyfrowe z przekraczaniem dziesiątek i bez niego.", "47 + 38 = 85."),
                ("Mnożenie jako wielokrotne dodawanie", "Zapis mnożenia i obliczanie iloczynów.", "3 × 5 = 5 + 5 + 5 = 15."),
                ("Dzielenie na równe części", "Podział, wynik dzielenia i sprawdzanie mnożeniem.", "18 ÷ 3 = 6, bo 3 × 6 = 18."),
                ("Tabliczka mnożenia", "Mnożenie i dzielenie do 100 oraz przemienność mnożenia.", "4 × 6 = 24 i 6 × 4 = 24."),
                ("Porównywanie liczb", "Znaki <, > i = oraz porządkowanie liczb.", "72 > 58, a 41 < 49."),
                ("Odcinki i łamane", "Rysowanie odcinków, mierzenie i rozpoznawanie łamanych.", "Odcinek AB ma dwa końce: A i B."),
                ("Obwód", "Obliczanie obwodu kwadratu i prostokąta.", "Kwadrat o boku 5 cm ma obwód 20 cm."),
                ("Zegar i kalendarz", "Pełne i połówkowe godziny, dni, tygodnie i miesiące.", "Jedna godzina to 60 minut, pół godziny to 30 minut."),
                ("Jednostki", "Centymetry, metry, kilogramy i litry.", "1 m = 100 cm, 1 kg = 1000 g."),
                ("Zadania tekstowe", "Wybór działania, zapis obliczenia i sprawdzenie wyniku.", "36 zł − 15 zł = 21 zł.")
            }),
            (Grade: 3, Lessons: new[]
            {
                ("Liczenie do 1000", "Dodawanie i odejmowanie, szacowanie i sprawdzanie wyniku.", "456 + 287 = 743."),
                ("Tabliczka mnożenia i dzielenia", "Działania do 100 i dzielenie z resztą.", "47 ÷ 6 = 7 r.5."),
                ("Mnożenie pisemne", "Mnożenie liczb wielocyfrowych przez liczby jednocyfrowe.", "126 × 4 = 504."),
                ("Dzielenie pisemne", "Algorytm dzielenia i interpretacja reszty.", "84 ÷ 7 = 12."),
                ("Kolejność działań", "Nawiasy oraz kolejność mnożenia i dodawania.", "8 + 3 × 5 = 23."),
                ("Ułamki jako części", "Połówki, ćwiartki i porównywanie ułamków.", "1/2 = 2/4, a 1/4 < 1/2."),
                ("Pole i obwód", "Pole prostokąta w jednostkach kwadratowych i obwód.", "6 cm × 4 cm ma pole 24 cm² i obwód 20 cm."),
                ("Jednostki czasu i masy", "Godziny, minuty, kilogramy i gramy.", "2 kg = 2000 g."),
                ("Oś liczbowa", "Ustawianie liczb, porównywanie i zaokrąglanie.", "350 leży między 300 a 400."),
                ("Dane i wykresy", "Czytanie tabel i wykresów słupkowych.", "Najwyższy słupek oznacza największą wartość.")
            }),
            (Grade: 4, Lessons: new[]
            {
                ("Duże liczby", "System dziesiątkowy, liczby wielocyfrowe i ich zapis słowny.", "307 245 = trzysta siedem tysięcy dwieście czterdzieści pięć."),
                ("Dodawanie i odejmowanie pisemne", "Algorytmy pisemne, pożyczanie i przenoszenie.", "125 + 238 = 363."),
                ("Mnożenie pisemne", "Mnożenie przez liczby wielocyfrowe i szacowanie.", "234 × 12 = 2808."),
                ("Dzielenie pisemne", "Dzielenie z resztą i sprawdzanie wyniku.", "375 ÷ 5 = 75."),
                ("Ułamki zwykłe", "Wartość ułamka, skracanie i rozszerzanie.", "2/4 = 1/2 po skróceniu przez 2."),
                ("Porównywanie ułamków", "Sprowadzanie do wspólnego mianownika i porównywanie.", "1/3 < 1/2, bo większy mianownik nie zawsze oznacza większą część."),
                ("Liczby dziesiętne", "Zapis dziesiętny, części dziesiąte i setne.", "0,25 = 25/100."),
                ("Jednostki i skale", "Jednostki długości, masy i pola oraz proste skale.", "1 km = 1000 m."),
                ("Geometria", "Kąty, prostokąty, kwadraty i proste równoległe oraz prostopadłe.", "Kąt prosty ma 90°."),
                ("Zadania tekstowe", "Kilkuetapowe obliczenia i zapisywanie danych.", "Kupiono 3 zeszyty po 8 zł: 3 × 8 = 24 zł.")
            }),
            (Grade: 5, Lessons: new[]
            {
                ("Działania na liczbach naturalnych", "Potęgi, kolejność działań i zaokrąglanie.", "2³ = 8, a 8 + 2 × 3 = 14."),
                ("Ułamki zwykłe", "Skracanie, rozszerzanie i działania na ułamkach.", "1/4 + 2/4 = 3/4."),
                ("Liczby mieszane", "Zamiana ułamka niewłaściwego i liczby mieszanej.", "7/3 = 2 1/3."),
                ("Liczby dziesiętne", "Dodawanie i odejmowanie sposobem pisemnym.", "2,75 + 1,25 = 4,00."),
                ("Mnożenie i dzielenie ułamków dziesiętnych", "Przesuwanie przecinka i działania pamięciowe.", "1,5 × 10 = 15."),
                ("Procenty", "Wprowadzenie procentu jako setnej części.", "25% = 25/100 = 1/4."),
                ("Trójkąty i czworokąty", "Klasyfikacja figur i sumy kątów.", "Suma kątów trójkąta wynosi 180°."),
                ("Pola figur", "Pole kwadratu, prostokąta i trójkąta.", "Pole trójkąta o podstawie 8 i wysokości 5: 8 × 5 ÷ 2 = 20."),
                ("Objętość", "Jednostki sześcienne i objętość prostopadłościanu.", "V = 3 × 4 × 5 = 60 cm³."),
                ("Liczby i diagramy", "Skala, średnia i odczytywanie danych.", "Średnia 4, 6 i 8 wynosi (4 + 6 + 8) ÷ 3 = 6.")
            }),
            (Grade: 6, Lessons: new[]
            {
                ("Liczby całkowite", "Liczby dodatnie i ujemne oraz porównywanie ich na osi.", "−5 < −2 < 3."),
                ("Działania na liczbach całkowitych", "Dodawanie i odejmowanie liczb o różnych znakach.", "−4 + 7 = 3."),
                ("Ułamki i liczby dziesiętne", "Wszystkie podstawowe działania i zamiany.", "0,6 = 3/5."),
                ("Procenty", "Obliczanie procentu liczby i wielkości przed zmianą.", "25% z 80 = 20."),
                ("Prędkość, droga i czas", "Zależność s = v × t i zamiana jednostek.", "Prędkość 60 km/h przez 2 h oznacza drogę 120 km."),
                ("Wyrażenia i wzory", "Obliczanie wartości z podstawieniem.", "Dla x = 5, 2x + 3 = 13."),
                ("Pola wielokątów", "Wzory na pola i rozkład figur na części.", "Pole trapezu: (a + b) × h ÷ 2."),
                ("Bryły", "Graniastosłupy, sześciany i ich siatki.", "Sześcian ma 6 kwadratowych ścian."),
                ("Objętość i jednostki", "Objętość graniastosłupa i zamiana jednostek.", "V = pole podstawy × wysokość."),
                ("Koło i liczba π", "Promień, średnica i obwód koła.", "Obwód koła: O = 2πr.")
            }),
            (Grade: 7, Lessons: new[]
            {
                ("Liczby wymierne", "Ułamki, liczby dziesiętne i działania na liczbach ujemnych.", "−1/2 + 3/4 = 1/4."),
                ("Potęgi i pierwiastki", "Potęgi liczb naturalnych i pierwiastki kwadratowe.", "5² = 25 i √25 = 5."),
                ("Wyrażenia algebraiczne", "Jednomiany, sumy algebraiczne i redukcja wyrazów.", "3x + 2x − 5 = 5x − 5."),
                ("Równania liniowe", "Rozwiązywanie równań i sprawdzanie rozwiązania.", "2x + 3 = 11, więc x = 4."),
                ("Nierówności", "Proste nierówności i przedstawianie rozwiązania.", "x + 2 > 5 oznacza x > 3."),
                ("Proporcjonalność", "Stosunki, proporcje i reguła trzech.", "Jeśli 3 kg kosztuje 12 zł, 5 kg kosztuje 20 zł."),
                ("Geometria kątów", "Kąty przyległe, wierzchołkowe i naprzemianległe.", "Kąty przyległe tworzą razem 180°."),
                ("Trójkąty i symetria", "Przystawanie trójkątów i symetralne.", "Trójkąty o jednakowych bokach i kątach są przystające."),
                ("Własności figur", "Czworokąty, przekątne i wielokąty foremne.", "Suma kątów czworokąta wynosi 360°."),
                ("Dane i prawdopodobieństwo", "Średnia, mediana i prawdopodobieństwo zdarzenia.", "Prawdopodobieństwo wyrzucenia orła wynosi 1/2.")
            }),
            (Grade: 8, Lessons: new[]
            {
                ("Pierwiastki i potęgi", "Własności potęg i pierwiastków oraz notacja naukowa.", "10³ = 1000 i √49 = 7."),
                ("Wyrażenia algebraiczne", "Wzory skróconego mnożenia i rozkład na czynniki.", "(a + b)² = a² + 2ab + b²."),
                ("Równania i układy", "Układy równań liniowych i interpretacja rozwiązania.", "x + y = 5 i x − y = 1 dają x = 3, y = 2."),
                ("Funkcje", "Funkcja liniowa, wykres i współczynnik kierunkowy.", "y = 2x + 1 przechodzi przez punkt (0, 1)."),
                ("Proporcjonalność", "Wielkości wprost i odwrotnie proporcjonalne.", "Dłuższy czas jazdy przy tej samej drodze oznacza mniejszą prędkość."),
                ("Podobieństwo", "Skala podobieństwa i proporcje boków.", "Skala 2:1 oznacza dwukrotnie większą figurę."),
                ("Twierdzenie Pitagorasa", "Obliczanie boków trójkąta prostokątnego.", "3² + 4² = 5²."),
                ("Bryły", "Pole i objętość graniastosłupów, ostrosłupów i walców.", "Objętość walca: V = πr²h."),
                ("Statystyka i prawdopodobieństwo", "Rozkłady danych, średnia i szacowanie prawdopodobieństwa.", "Dla 2, 4 i 6 średnia wynosi 4."),
                ("Powtórka egzaminacyjna", "Strategie rozwiązywania zadań zamkniętych i otwartych.", "Zawsze zapisuj dane, wzór i jednostkę końcowego wyniku.")
            })
        };

        foreach (var grade in grades)
        {
            var courseTitle = $"Matematyka – Klasa {grade.Grade}";
            var course = await db.Courses.Include(value => value.Lessons)
                .SingleOrDefaultAsync(value => value.Title == courseTitle);

            if (course is null)
            {
                course = new Course
                {
                    Title = courseTitle,
                    Description = $"Rozbudowany kurs matematyki dla klasy {grade.Grade}.",
                    Category = "Matematyka",
                    ImageUrl = null
                };
                db.Courses.Add(course);
                await db.SaveChangesAsync();
            }

            for (var index = 0; index < grade.Lessons.Length; index++)
            {
                var lesson = grade.Lessons[index];
                var order = index + 1;
                if (course.Lessons.Any(existing => existing.Order == order))
                {
                    continue;
                }

                course.Lessons.Add(new Lesson
                {
                    CourseId = course.Id,
                    Title = $"Lekcja {order}: {lesson.Item1}",
                    Description = lesson.Item2,
                    Content = $$"""
                    Lekcja {{order}} – {{lesson.Item1}}

                    Cel lekcji:
                    {{lesson.Item2}}

                    Przykład:
                    {{lesson.Item3}}

                    Zadanie:
                    Zapisz dane, wybierz odpowiedni wzór lub działanie, oblicz i sprawdź wynik.

                    Podsumowanie:
                    Powtórz nową zasadę i wykonaj jeszcze dwa przykłady własnymi słowami.
                    """,
                    Order = order
                });
            }
            await db.SaveChangesAsync();
        }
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
            ["Słownictwo A2"] = await GetOrCreateCategoryAsync(db, userId, "Słownictwo A2", "Koreańskie słowa na poziomie podstawowym A2."),
            ["Słownictwo B1"] = await GetOrCreateCategoryAsync(db, userId, "Słownictwo B1", "Koreańskie słowa na poziomie średniozaawansowanym B1."),
            ["Słownictwo B2"] = await GetOrCreateCategoryAsync(db, userId, "Słownictwo B2", "Koreańskie słowa na poziomie wyższym średniozaawansowanym B2."),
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

        await SeedCsvAsync(
            db,
            userId,
            categories["Słownictwo A2"],
            Path.Combine(seedRoot, "KoreanA2Words.csv"),
            categories,
            "A2");
        await SeedCsvAsync(
            db,
            userId,
            categories["Słownictwo B1"],
            Path.Combine(seedRoot, "KoreanB1Words.csv"),
            categories,
            "B1");
        await SeedCsvAsync(
            db,
            userId,
            categories["Słownictwo B2"],
            Path.Combine(seedRoot, "KoreanB2Words.csv"),
            categories,
            "B2");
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
        Dictionary<string, VocabularyCategory>? topicCategories = null,
        string? cefrLevelOverride = null)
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

        while (await reader.ReadLineAsync() is { } line)
        {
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

            var cefrLevel = cefrLevelOverride ?? "A1";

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
