using System.Security.Cryptography;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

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

    public static async Task<bool> EnsurePortfolioHubSsoUserAsync(
        CourseDbContext db,
        IConfiguration configuration
    )
    {
        var configuredSubject = configuration[
            "PortfolioHubSso:AllowedSubject"
        ];
        var subject = string.IsNullOrWhiteSpace(configuredSubject)
            ? "TestUser"
            : configuredSubject.Trim();
        var configuredDemoEmail = configuration[
            "PortfolioHubSso:DemoUserEmail"
        ];
        var hasConfiguredDemoEmail = !string.IsNullOrWhiteSpace(
            configuredDemoEmail
        );
        var email = !hasConfiguredDemoEmail
            ? subject.Contains('@', StringComparison.Ordinal)
                ? subject.ToLowerInvariant()
                : "testuser@courseplatform.local"
            : configuredDemoEmail!.Trim().ToLowerInvariant();

        var emailExists = await db.Users.AnyAsync(user => user.Email == email);
        var subjectExists = await db.Users.AnyAsync(
            user => user.Name == subject && user.EmailConfirmed
        );
        if (
            (hasConfiguredDemoEmail && emailExists)
            || (!hasConfiguredDemoEmail && subjectExists)
            || (emailExists && subject.Contains('@', StringComparison.Ordinal))
        )
        {
            return false;
        }

        if (emailExists)
        {
            email = $"testuser-{Guid.NewGuid():N}@courseplatform.local";
        }

        var randomPassword = Convert.ToHexString(
            RandomNumberGenerator.GetBytes(32)
        );
        db.Users.Add(new User
        {
            Email = email,
            Name = subject,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(randomPassword),
            EmailConfirmed = true
        });
        await db.SaveChangesAsync();
        return true;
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

        var mathCourses = await db.Courses
            .Include(value => value.Lessons)
            .Where(value =>
                value.Title == "Matematyka" ||
                value.Title.StartsWith("Matematyka – Klasa "))
            .ToListAsync();
        var combinedCourse = mathCourses
            .SingleOrDefault(value => value.Title == "Matematyka");
        var gradeCourses = new Dictionary<int, Course>();

        foreach (var grade in grades)
        {
            var title = $"Matematyka – Klasa {grade.Grade}";
            var gradeCourse = mathCourses.SingleOrDefault(
                value => value.Title == title);
            if (gradeCourse is null)
            {
                gradeCourse = new Course
                {
                    Title = title,
                    Category = "Matematyka"
                };
                db.Courses.Add(gradeCourse);
            }

            gradeCourse.Title = title;
            gradeCourse.Description =
                $"Kompletny program matematyki dla klasy {grade.Grade}: 20 poziomów, praktyczne wyzwania i przykłady krok po kroku.";
            gradeCourse.Category = "Matematyka";
            gradeCourse.ImageUrl = null;
            gradeCourses.Add(grade.Grade, gradeCourse);
        }

        await db.SaveChangesAsync();

        foreach (var grade in grades)
        {
            var gradeCourse = gradeCourses[grade.Grade];
            var lessonTopics = grade.Lessons
                .Select(lesson => new MathLessonTopic(
                    lesson.Item1,
                    lesson.Item2,
                    lesson.Item3,
                    null,
                    null))
                .Concat(MathCurriculumExtensions.ForGrade(grade.Grade)
                    .Select(lesson => new MathLessonTopic(
                        lesson.Title,
                        lesson.Description,
                        lesson.Example,
                        lesson.Practice,
                        lesson.Answers)))
                .ToArray();

            for (var lessonIndex = 0; lessonIndex < lessonTopics.Length; lessonIndex++)
            {
                var lesson = lessonTopics[lessonIndex];
                var localOrder = lessonIndex + 1;
                var legacyLessonIndex = Array.FindIndex(
                    grade.Lessons,
                    value => value.Item1 == lesson.Title);
                var legacyOrder = legacyLessonIndex >= 0
                    ? (grade.Grade - 1) * 10 + legacyLessonIndex + 1
                    : 0;
                var existingLesson = gradeCourse.Lessons.FirstOrDefault(
                    value => value.Title.EndsWith(
                        $": {lesson.Title}",
                        StringComparison.Ordinal));
                existingLesson ??= legacyOrder > 0
                    ? combinedCourse?.Lessons.SingleOrDefault(
                        value => value.Order == legacyOrder)
                    : null;
                if (existingLesson is not null &&
                    combinedCourse?.Lessons.Contains(existingLesson) == true)
                {
                    combinedCourse.Lessons.Remove(existingLesson);
                    gradeCourse.Lessons.Add(existingLesson);
                }

                var lessonPlan = grade.Grade == 7 &&
                    lesson.Title.Contains("średnia", StringComparison.OrdinalIgnoreCase)
                    ? GetMeanLessonPlan()
                    : lesson.Practice is null
                    ? GetMathLessonPlan(grade.Grade, lesson.Title)
                    : (
                        Explanation: $"Przeanalizuj przykład i wybierz sposób, który pomoże rozwiązać podobne zadanie: {lesson.Example}",
                        Examples: lesson.Example,
                        Practice: lesson.Practice,
                        Answers: lesson.Answers ?? string.Empty);
                var teaching = MathLessonTeaching.ForLesson(
                    grade.Grade,
                    lesson.Title,
                    lesson.Example);
                var mission = GetMathMission(grade.Grade, lesson.Title);
                var content = $$"""
                ## Cel lekcji
                {{lesson.Description}}

                ## Co musisz zrozumieć
                {{lesson.Example}}

                {{teaching.Intuition}}

                {{lessonPlan.Explanation}}

                ## Rozwiązane przykłady
                {{lessonPlan.Examples}}

                {{teaching.Examples}}

                ## 🎯 Twoja misja
                {{mission}}

                {{lessonPlan.Practice}}

                ## Odpowiedzi i sprawdzenie
                {{lessonPlan.Answers}}

                ## Podsumowanie
                Zapisz najważniejszą zasadę własnymi słowami, wykonaj jedno ćwiczenie bez patrzenia na rozwiązanie i sprawdź jednostkę oraz wynik.
                """;

                if (existingLesson is not null)
                {
                    existingLesson.CourseId = gradeCourse.Id;
                    existingLesson.Order = localOrder;
                    existingLesson.Title = $"Lekcja {localOrder}: {lesson.Title}";
                    existingLesson.Description = lesson.Description;
                    existingLesson.Content = content;
                }
                else
                {
                    gradeCourse.Lessons.Add(new Lesson
                    {
                        Title = $"Lekcja {localOrder}: {lesson.Title}",
                        Description = lesson.Description,
                        Content = content,
                        Order = localOrder
                    });
                }
            }

            var extraLessons = gradeCourse.Lessons
                .Where(value => value.Order > lessonTopics.Length)
                .ToList();
            if (extraLessons.Count > 0)
            {
                db.Lessons.RemoveRange(extraLessons);
            }
        }

        if (combinedCourse is not null)
        {
            var remainingLessons = combinedCourse.Lessons.ToList();
            if (remainingLessons.Count > 0)
            {
                db.Lessons.RemoveRange(remainingLessons);
            }

            db.Courses.Remove(combinedCourse);
        }

        await db.SaveChangesAsync();
    }

    private sealed record MathLessonTopic(
        string Title,
        string Description,
        string Example,
        string? Practice,
        string? Answers);

    private static string GetMathMission(int grade, string title)
    {
        if (title.Contains("Pieniądze") || title.Contains("Procent"))
        {
            return "Misja zakupowa: zaplanuj wydatek, policz koszt i sprawdź, ile zostanie w portfelu.";
        }

        if (title.Contains("Czas") || title.Contains("Zegar") || title.Contains("Prędkość"))
        {
            return "Misja podróżnika: ułóż plan wyprawy i sprawdź, kiedy dotrzesz do celu.";
        }

        if (title.Contains("Geometria") || title.Contains("Kształty") || title.Contains("Pola") || title.Contains("Obwód"))
        {
            return "Misja projektanta: zaplanuj kształt, zmierz go i sprawdź, ile materiału potrzebujesz.";
        }

        if (title.Contains("Ułamki") || title.Contains("mieszane"))
        {
            return "Misja kucharza: podziel porcje sprawiedliwie i zapisz, jaka część przypadnie każdej osobie.";
        }

        if (title.Contains("Dane") || title.Contains("wykres") || title.Contains("diagram"))
        {
            return "Misja detektywa: znajdź wskazówki w danych i odkryj, co wydarzyło się najczęściej.";
        }

        return grade <= 3
            ? "Misja odkrywcy: rozwiąż każde zadanie i pokaż, jak doszedłeś do wyniku."
            : "Wyzwanie matematyczne: wybierz najlepszą strategię, policz i sprawdź, czy wynik ma sens.";
    }

    private static (
        string Explanation,
        string Examples,
        string Practice,
        string Answers) GetMeanLessonPlan() =>
    (
        """
        ### Najpierw intuicja: co znaczy „po równo”?

        Wyobraź sobie trzy osoby, które zdobyły 4, 6 i 8 punktów. Możemy zebrać wszystkie punkty do jednej puli, a potem rozdzielić je tak, aby każda osoba dostała tyle samo. Razem jest 18 punktów. Po podziale każda osoba dostaje 6 punktów.

        Właśnie tę wspólną, wyrównaną wartość nazywamy średnią arytmetyczną. Średnia nie musi być wynikiem, który naprawdę pojawił się w danych — opisuje typową wartość po równym podziale całej sumy.

        **Obraz w głowie:** słupki o wysokościach 4, 6 i 8 można „przesuwać” między sobą. Nic nie dodajemy ani nie tracimy; wyrównujemy je do wysokości 6.

        ### Wzór

        **Średnia = suma wszystkich wartości ÷ liczba wartości**

        Jeśli mamy wyniki `x₁, x₂, ..., xₙ`, zapisujemy:

        **x̄ = (x₁ + x₂ + ... + xₙ) ÷ n**

        - `x̄` oznacza średnią.
        - `x₁, x₂, ...` to kolejne zebrane wyniki.
        - `n` to liczba wyników, a nie ich suma.

        **Kolejność jest ważna:** najpierw dodaj wszystkie wyniki, potem policz, ile ich jest, a na końcu podziel sumę przez tę liczbę.
        """,
        """
        ### Przykład 1: średnia trzech wyników

        Wyniki to `4, 6, 8`.

        1. Dodajemy wyniki: `4 + 6 + 8 = 18`.
        2. Liczymy wyniki: są **3**.
        3. Dzielimy sumę przez ich liczbę: `18 ÷ 3 = 6`.

        **Średnia wynosi 6.** Sprawdzenie: trzy równe wyniki po 6 punktów dają tę samą sumę: `6 + 6 + 6 = 18`.

        ### Przykład 2: średnia ocen

        Zosia dostała oceny `5, 4, 3, 4`.

        1. Suma ocen: `5 + 4 + 3 + 4 = 16`.
        2. Liczba ocen: `4`.
        3. Średnia: `16 ÷ 4 = 4`.

        Średnia ocen Zosi to **4**.

        ### Przykład 3: średnia nie musi być całkowita

        Czas czytania wyniósł `5, 6, 7, 8 i 10 minut`.

        1. Suma: `5 + 6 + 7 + 8 + 10 = 36 minut`.
        2. Jest `5` pomiarów.
        3. `36 ÷ 5 = 7,2 minuty`.

        Średni czas to **7,2 minuty**. To około 7 minut i 12 sekund — nie trzeba, żeby taki wynik pojawił się wśród pomiarów.
        """,
        """
        ### Spróbuj samodzielnie

        **Zadanie 1 · rozgrzewka**
        Bartek zdobył `3, 5 i 7` punktów w trzech rundach. Jaki wynik miałby w każdej rundzie, gdyby łączną liczbę punktów podzielić po równo?

        **Zadanie 2 · z życia**
        Przez cztery dni Lena ćwiczyła odpowiednio `20, 30, 25 i 25 minut`. Oblicz średni czas ćwiczeń na dzień. Zapisz sumę, liczbę dni i dzielenie.

        **Zadanie 3 · trochę trudniejsze**
        Cztery sprawdziany dały średnią `6`. Trzy wyniki to `5, 6 i 7`. Ile punktów było na czwartym sprawdzianie?

        **Wskazówka:** średnia pomnożona przez liczbę wyników mówi, jaka powinna być ich łączna suma.

        ### Kiedy średnia może mylić?

        W pięcioosobowej grupie cztery osoby mają po 20 zł, a jedna 120 zł. Średnia to `200 ÷ 5 = 40 zł`, choć żadna z czterech osób nie ma 40 zł. Bardzo wysoka albo bardzo niska wartość może mocno zmienić średnią. Dlatego przy porównywaniu grup czasem sprawdzamy też **medianę**, czyli środkową wartość po uporządkowaniu danych.
        """,
        """
        1. `3 + 5 + 7 = 15`; są 3 rundy; `15 ÷ 3 = 5`. Średnia to **5 punktów**.
        2. `20 + 30 + 25 + 25 = 100`; są 4 dni; `100 ÷ 4 = 25`. Średnio **25 minut dziennie**.
        3. Cztery wyniki o średniej 6 muszą mieć sumę `4 × 6 = 24`. Znane wyniki sumują się do `5 + 6 + 7 = 18`, więc czwarty wynik to `24 − 18 = 6`. Odpowiedź: **6 punktów**.
        """);

    private static (string Explanation, string Examples, string Practice, string Answers) GetMathLessonPlan(int grade, string title)
    {
        if (grade == 1)
        {
            if (title.Contains("Liczenie")) return (
                "Najpierw policz wszystkie elementy jeden po drugim, potem porównaj liczebność zbiorów.",
                "1. W zbiorze są 6 czerwonych i 4 niebieskie krążki; razem jest 10 krążków.\n2. W koszu jest 8 jabłek i 5 gruszek. Jabłek jest o 3 więcej.",
                "1. Policz: 5 + 3?\n2. O których liczbach mowa: 7 i 4 — która jest większa i o ile?\n3. Ułóż liczby 12, 8, 15 od najmniejszej do największej.",
                "1. 5, 3 i razem 8 elementów.\n2. 7 > 4, jest większa o 3.\n3. 8, 12, 15.");
            if (title.Contains("Dodawanie")) return (
                "Rozbij drugi składnik tak, aby najpierw utworzyć pełną dziesiątkę.",
                "1. 8 + 5: najpierw 8 + 2 = 10, potem 10 + 3 = 13.\n2. 6 + 7: 6 + 4 = 10, potem 10 + 3 = 13.",
                "1. Oblicz 9 + 6.\n2. Oblicz 7 + 8.\n3. W pudełku są 4 kredki i dodano 9. Ile jest razem?",
                "1. 15.\n2. 15.\n3. 13 kredek.");
            if (title.Contains("Odejmowanie")) return (
                "Wynik odejmowania sprawdzamy, dodając odjemnik do otrzymanej różnicy.",
                "1. 14 − 6 = 8, bo 8 + 6 = 14.\n2. 20 − 7 = 13, bo 13 + 7 = 20.",
                "1. Oblicz 13 − 5.\n2. Oblicz 18 − 9.\n3. Z 16 cukierków zjedzono 7. Ile zostało?",
                "1. 8.\n2. 9.\n3. 9 cukierków.");
            if (title.Contains("Pieniądze")) return (
                "Dodaj wartości wszystkich monet i banknotów, a resztę oblicz jako odejmowanie.",
                "1. 5 zł + 2 zł + 1 zł = 8 zł.\n2. Za cenę 6 zł zapłacono banknotem 10 zł; reszta wynosi 4 zł.",
                "1. Oblicz wartość 2 zł + 2 zł + 5 zł.\n2. Różnica ceny 7 zł i płatności 10 zł.\n3. Masz 9 zł i kupujesz baton za 3 zł. Ile zostanie?",
                "1. 9 zł.\n2. 3 zł.\n3. 6 zł.");
            if (title.Contains("Czas")) return (
                "Najpierw odczytaj wskazówkę godzinową, a potem minutową; pełna godzina to dokładnie 60 minut.",
                "1. Duża wskazówka na 12 i mała na 4 oznaczają 4:00.\n2. Od 2:00 do 3:00 upłynęła 1 godzina.",
                "1. Odczytaj godzinę: mała wskazówka 7, duża 12.\n2. Ile minut trwa pół godziny?\n3. Co upływa wcześniej: 30 minut czy 1 godzina?",
                "1. 7:00.\n2. 30 minut.\n3. 30 minut.");
            if (title.Contains("Kształty")) return (
                "Nazywaj figury na podstawie liczby boków i ich kształtu; wierzchołek to punkt spotkania boków.",
                "1. Trójkąt ma 3 boki i 3 wierzchołki.\n2. Prostokąt ma 4 boki; przeciwległe boki są równoległe.",
                "1. Ile boków ma kwadrat?\n2. Nazwij figurę bez boków.\n3. Narysuj trójkąt i zaznacz jeden wierzchołek.",
                "1. 4.\n2. Koło.\n3. Trójkąt z zaznaczonym punktem oznaczającym wierzchołek.");
            if (title.Contains("Kierunki")) return (
                "Przy określaniu położenia ustal punkt odniesienia, np. miejsce nauczyciela lub drzwi.",
                "1. Piłka leży przed krzesłem.\n2. Zajęcze biurko jest po prawej stronie, jeśli patrzysz od klasy.",
                "1. Wskaż przedmiot nad ławką.\n2. Wskaż przedmiot po lewej stronie zeszytu.\n3. Co oznacza położenie 'za oknem'?",
                "1. Np. lampę.\n2. Zależy od ustawienia zeszytu.\n3. Po drugiej stronie okna.");
            if (title.Contains("Mierzenie")) return (
                "Linijkę przykładamy zerem do początku mierzonego przedmiotu i odczytujemy liczbę przy jego końcu.",
                "1. Ołówek o końcu przy liczbie 14 ma długość 14 cm.\n2. Pasek o długości 8 cm jest krótszy od 12 cm o 4 cm.",
                "1. Zmierz długość zeszytu w centymetrach.\n2. Porównaj 9 cm i 14 cm.\n3. O ile 1 metr jest dłuższy od 40 cm?",
                "1. Zależy od zeszytu.\n2. 14 cm > 9 cm.\n3. 60 cm.");
            if (title.Contains("Symetria") || title.Contains("rytmy")) return (
                "Symetrię sprawdzamy przez złożenie figury, a rytm przez powtarzanie tego samego układu.",
                "1. Serce złożone na pół ma połówki o takim samym kształcie.\n2. Rytm: czerwony, niebieski, czerwony, niebieski.",
                "1. Ile powtórzeń będzie po czerwony-niebieski-czerwony-niebieski-czerwony?\n2. Narysuj oś symetrii kwadratu.\n3. Uzupełnij rytm: trójkąt, koło, trójkąt, ...",
                "1. Pięć elementów.\n2. Kwadrat ma kilka osi symetrii.\n3. Koło.");
            return (
                "W zadaniu wypisz dane, wybierz działanie i napisz pełną odpowiedź z jednostką.",
                "1. Było 9 kredek, dodano 4: 9 + 4 = 13.\n2. Zostało 7 jabłek po odjęciu 3: 10 − 3 = 7.",
                "1. Ula miała 8 zł i dostała 5 zł. Ile ma razem?\n2. W autobusie było 12 osób, 5 wysiadło. Ile zostało?\n3. Ala kupiła 3 zeszyty po 6 zł. Ile zapłaciła?",
                "1. 13 zł.\n2. 7 osób.\n3. 18 zł.");
        }

        if (grade == 2)
        {
            if (title.Contains("Dodawanie") || title.Contains("odejmowanie")) return ("Przy dodawaniu i odejmowaniu liczb dwucyfrowych oblicz dziesiątki i jedności osobno, a wynik sprawdź działaniem odwrotnym.", "1. 28 + 35: 20 + 30 = 50, 8 + 5 = 13, razem 63.\n2. 85 − 38 = 47, bo 47 + 38 = 85.", "1. 36 + 27.\n2. 54 + 29.\n3. 83 − 29.", "1. 63.\n2. 83.\n3. 54.");
            if (title.Contains("Mnożenie") && !title.Contains("Tabliczka")) return ("Mnożenie to skrócone dodawanie równych składników.", "1. 4 × 3 = 3 + 3 + 3 + 3 = 12.\n2. 5 × 2 = 2 + 2 + 2 + 2 + 2 = 10.", "1. Zapisz 6 × 4 jako dodawanie.\n2. Oblicz 3 × 7.\n3. Oblicz 4 × 5.", "1. 4 + 4 + 4 + 4 + 4 + 4 = 24.\n2. 21.\n3. 20.");
            if (title.Contains("Dzielenie")) return ("Dzielenie sprawdzamy mnożeniem: iloraz pomnożony przez dzielnik daje dzielną.", "1. 20 ÷ 4 = 5, bo 5 × 4 = 20.\n2. 18 ÷ 3 = 6.", "1. 24 ÷ 6.\n2. 28 ÷ 7.\n3. 30 ÷ 5.", "1. 4.\n2. 4.\n3. 6.");
            if (title.Contains("Tabliczka")) return ("Przemienność mnożenia oznacza, że kolejność czynników nie zmienia iloczynu.", "1. 7 × 8 = 56.\n2. 6 × 9 = 54 i 9 × 6 = 54.", "1. Oblicz 8 × 7.\n2. Oblicz 9 × 6.\n3. Oblicz 6 × 6.", "1. 56.\n2. 54.\n3. 36.");
            if (title.Contains("Porównywanie")) return ("Porównując liczby, najpierw porównaj liczbę dziesiątek, potem jedności.", "1. 48 < 84.\n2. 75 > 57.\n3. 63 = 63.", "1. Wstaw znak: 39 ___ 93.\n2. Uporządkuj: 81, 18, 48.\n3. Wstaw znak: 56 ___ 56.", "1. <.\n2. 18, 48, 81.\n3. =.");
            if (title.Contains("Odcinki") || title.Contains("łamane")) return ("Odcinek ma dwa końce i mierzy konkretną odległość; łamana składa się z odcinków.", "1. Odcinek AB ma końce A i B.\n2. Trzy odcinki tworzą łamaną złożoną z 3 części.", "1. Narysuj odcinek 7 cm.\n2. Ile końców ma odcinek?\n3. Z ilu odcinków może składać się łamana otwarta?", "1. Długość 7 cm.\n2. 2.\n3. Z co najmniej 2.");
            if (title.Contains("Obwód")) return ("Obwód liczymy, dodając długości wszystkich boków figury.", "1. Kwadrat o boku 6 cm ma obwód 4 × 6 = 24 cm.\n2. Prostokąt 5 cm × 3 cm ma obwód 2 × 5 + 2 × 3 = 16 cm.", "1. Obwód kwadratu o boku 7 cm.\n2. Obwód prostokąta 4 cm × 6 cm.\n3. Trójkąt o bokach 3, 4 i 5 cm.", "1. 28 cm.\n2. 20 cm.\n3. 12 cm.");
            if (title.Contains("Zegar")) return ("Jedna godzina ma 60 minut, dobę tworzą 24 godziny, a tydzień ma 7 dni.", "1. 1/2 godziny = 30 minut.\n2. Od 10:00 do 11:30 upłynęło 90 minut.", "1. Ile dni ma tydzień?\n2. Ile minut ma półtorej godziny?\n3. Czy 2 tygodnie to 14 dni?", "1. 7.\n2. 90.\n3. Tak.");
            if (title.Contains("Jednostki")) return ("Do zamiany jednostek najpierw zapamiętaj podstawowe zależności, np. 1 m = 100 cm.", "1. 3 m = 300 cm.\n2. 2 kg = 2000 g.", "1. Zamień 2 m na cm.\n2. Zamień 500 cm na m.\n3. Zamień 3 kg na g.", "1. 200 cm.\n2. 5 m.\n3. 3000 g.");
            return ("Dane zadania podziel na to, co wiemy i co mamy obliczyć.", "1. 36 zł − 15 zł = 21 zł.\n2. 4 paczki po 5 jabłek: 4 × 5 = 20 jabłek.", "1. Tomek miał 52 zł i kupił książkę za 24 zł. Ile zostało?\n2. 5 pudełek po 6 piłek. Ile piłek?\n3. 30 cukierków podzielono po 5 osobom. Ile osób otrzymało cukierki?", "1. 28 zł.\n2. 30.\n3. 6.");
        }

        if (grade >= 3)
        {
            return GetHigherMathLessonPlan(grade, title);
        }

        return ("Wypisz dane, wzór lub działanie, wykonaj obliczenia i sprawdź jednostkę.",
            "1. 12 + 8 = 20.\n2. 20 − 7 = 13.",
            "1. Oblicz 15 + 9.\n2. Oblicz 28 − 13.\n3. Sprawdź wynik poprawnością działania odwrotnego.",
            "1. 24.\n2. 15.\n3. np. 28 = 13 + 15.");
    }

    private static (string Explanation, string Examples, string Practice, string Answers) GetHigherMathLessonPlan(int grade, string title)
    {
        if (grade == 3)
        {
            if (title.Contains("Liczenie") || title.Contains("1000")) return ("Przy dodawaniu i odejmowaniu do 1000 warto szacować wynik i sprawdzać go działaniem odwrotnym.", "1. 456 + 287 = 743.\n2. 800 − 235 = 565.", "1. 325 + 468.\n2. 902 − 357.\n3. 640 − 215.", "1. 793.\n2. 545.\n3. 425.");
            if (title.Contains("mnożenia") || title.Contains("Tabliczka")) return ("Dzielenie z resztą sprawdzamy wzorem dzielna = dzielnik × iloraz + reszta.", "1. 47 ÷ 6 = 7 r.5, bo 6 × 7 + 5 = 47.\n2. 35 ÷ 8 = 4 r.3.", "1. 29 ÷ 5.\n2. 43 ÷ 7.\n3. 50 ÷ 8.", "1. 5 r.4.\n2. 6 r.1.\n3. 6 r.2.");
            if (title.Contains("Mnożenie pisemne")) return ("Mnożenie pisemne wykonuj od prawej strony i odpowiednio przenieś dziesiątki.", "1. 126 × 4 = 504.\n2. 235 × 3 = 705.", "1. 148 × 5.\n2. 327 × 3.\n3. 216 × 4.", "1. 740.\n2. 981.\n3. 864.");
            if (title.Contains("Dzielenie pisemne")) return ("Dziel kolejne cyfry dzielnej i zapisuj wynik nad odpowiednią cyfrą.", "1. 84 ÷ 7 = 12.\n2. 96 ÷ 8 = 12.", "1. 72 ÷ 6.\n2. 128 ÷ 8.\n3. 195 ÷ 5.", "1. 12.\n2. 16.\n3. 39.");
            if (title.Contains("Kolejność")) return ("Najpierw nawiasy, potem mnożenie i dzielenie, na końcu dodawanie i odejmowanie.", "1. 8 + 3 × 5 = 8 + 15 = 23.\n2. (8 + 3) × 5 = 11 × 5 = 55.", "1. 18 + 6 × 2.\n2. (18 + 6) × 2.\n3. 30 − 12 ÷ 3.", "1. 30.\n2. 48.\n3. 26.");
            if (title.Contains("Ułamki")) return ("Licznik mówi, ile części bierzemy; mianownik, na ile równych części podzielono całość.", "1. 1/2 = 2/4.\n2. 3/4 pizzy to więcej niż 1/2 pizzy.", "1. Zamień 1/2 na ułamek o mianowniku 8.\n2. Porównaj 1/4 i 3/4.\n3. Jaką część koła stanowią 2 ćwiartki?", "1. 4/8.\n2. 1/4 < 3/4.\n3. 1/2.");
            if (title.Contains("Pole") || title.Contains("obwód")) return ("Pole prostokąta to iloczyn długości boków; obwód to suma wszystkich boków.", "1. 6 × 4 = 24 cm².\n2. 2 × 6 + 2 × 4 = 20 cm.", "1. Pole prostokąta 7 cm × 3 cm.\n2. Obwód 7 cm × 3 cm.\n3. Pole kwadratu o boku 5 cm.", "1. 21 cm².\n2. 20 cm.\n3. 25 cm².");
            if (title.Contains("Jednostki")) return ("Jednostki czasu i masy zamieniamy według ustalonych zależności.", "1. 2 kg = 2000 g.\n2. 1 godzina 30 minut = 90 minut.", "1. Zamień 3 kg na g.\n2. Zamień 2 godziny na minuty.\n3. Zamień 150 minut na godziny i minuty.", "1. 3000 g.\n2. 120 min.\n3. 2 godz. 30 min.");
            if (title.Contains("Oś")) return ("Na osi liczbowej liczba po prawej stronie jest większa od liczby po lewej.", "1. 350 leży między 300 a 400.\n2. 1000 > 999.", "1. Umieść 275, 325 i 400 na osi od 200 do 400.\n2. Zaokrąglij 347 do setek.\n3. Porównaj 805 i 850.", "1. 275, 325, 400.\n2. 300.\n3. 805 < 850.");
            return ("Dane z wykresu odczytujemy w trzech krokach: oś, słupek i wartość.", "1. Najwyższy słupek oznacza największą wartość.\n2. Suma danych 10, 15 i 5 wynosi 30.", "1. Odczytaj największą wartość z tabeli.\n2. Oblicz sumę danych.\n3. Porównaj dwie wartości.", "1. Maksymalna liczba.\n2. Suma wszystkich wartości.\n3. Różnica lub znak porównania.");
        }

        if (grade == 4)
        {
            if (title.Contains("Duże") || title.Contains("liczby")) return ("Przy pisaniu dużych liczb grupuj cyfry od prawej po trzy.", "1. 307 245 = 307 tys. 245.\n2. 1 000 > 999.", "1. Zapisz słownie 54 208.\n2. Zapisz cyframi: dwieście sześć tysięcy pięćdziesiąt.\n3. Porównaj 99 999 i 100 000.", "1. pięćdziesiąt cztery tysiące dwieście osiem.\n2. 206 050.\n3. 99 999 < 100 000.");
            if (title.Contains("Dodawanie") || title.Contains("odejmowanie")) return ("Dodawanie i odejmowanie pisemne wykonuj z zachowaniem pozycji dziesiętnych: jedności pod jednościami.", "1. 125 + 238 = 363.\n2. 503 − 278 = 225.", "1. 746 + 189.\n2. 1002 − 375.\n3. 468 − 279.", "1. 935.\n2. 627.\n3. 189.");
            if (title.Contains("Mnożenie pisemne")) return ("Mnożenie pisemne rozpoczynam od prawej strony, a przy mnożeniu przez dziesiątki przesuwam wynik o jedno miejsce.", "1. 234 × 12 = 2808.\n2. 125 × 8 = 1000.", "1. 348 × 6.\n2. 215 × 14.\n3. 407 × 5.", "1. 2088.\n2. 3010.\n3. 2035.");
            if (title.Contains("Dzielenie pisemne")) return ("Każdą cyfrę dzielnej analizuj kolejno i sprawdzaj wynik mnożeniem.", "1. 375 ÷ 5 = 75.\n2. 684 ÷ 9 = 76.", "1. 864 ÷ 8.\n2. 735 ÷ 7.\n3. 648 ÷ 6.", "1. 108.\n2. 105.\n3. 108.");
            if (title.Contains("Ułamki") || title.Contains("ułamków")) return ("Porównując ułamki o różnych mianownikach, sprowadź je do wspólnego mianownika. Rozszerzenie mnoży obie części ułamka przez tę samą liczbę.", "1. 2/4 = 1/2.\n2. 2/3 = 4/6.\n3. 1/3 < 1/2, ponieważ 2/6 < 3/6.", "1. Skróć 6/8.\n2. Rozszerz 2/5 przez 3.\n3. Porównaj 3/4 i 2/3.", "1. 3/4.\n2. 6/15.\n3. 3/4 > 2/3.");
            if (title.Contains("dziesiętne")) return ("Przecinek oddziela całości od części dziesiętnych i setnych.", "1. 0,25 = 25/100.\n2. 3,7 = 3 7/10.", "1. Zapisz 0,6 jako ułamek.\n2. Zapisz 125/100 jako liczbę dziesiętną.\n3. Porównaj 0,5 i 0,49.", "1. 6/10 = 3/5.\n2. 1,25.\n3. 0,50 > 0,49.");
            if (title.Contains("Jednostki")) return ("Przeliczaj jednostki przez odpowiednią mnożną: 1 km = 1000 m, 1 m = 100 cm.", "1. 2 km = 2000 m.\n2. 1 cm² to kwadrat o boku 1 cm.", "1. 3 km na metry.\n2. 250 cm na metry i centymetry.\n3. Skala 1:100 dla odcinka 2 cm.", "1. 3000 m.\n2. 2 m 50 cm.\n3. 200 cm w rzeczywistości.");
            if (title.Contains("Geometria")) return ("Kąt prosty ma 90°, kąty przyległe mają razem 180°; proste równoległe nigdy się nie przecinają.", "1. Kąt prosty ma 90°.\n2. Suma kątów trójkąta wynosi 180°.", "1. Narysuj kąt ostry.\n2. Podaj miarę kąta prostego.\n3. Czy 55° i 125° tworzą kąty przyległe?", "1. Kąt <90°.\n2. 90°.\n3. Tak.");
            return ("Zapisuj dane i jednostki, następnie wybierz działanie lub wzór.", "1. 3 zeszyty po 8 zł: 3 × 8 = 24 zł.\n2. 24 zł podzielono na 3 osoby: 8 zł na osobę.", "1. 4 bilety po 12 zł.\n2. 45 zł na 5 osób.\n3. 18 kg rozdano po 3 kg.", "1. 48 zł.\n2. 9 zł.\n3. 6 os.");
        }

        if (grade == 5)
        {
            if (title.Contains("liczbach naturalnych")) return ("Potęga informuje o wielokrotnym mnożeniu tej samej podstawy; kolejność działań zaczyna się od potęg i nawiasów.", "1. 2³ = 2 × 2 × 2 = 8.\n2. 8 + 2 × 3 = 8 + 6 = 14.", "1. Oblicz 3².\n2. Oblicz 5 + 4 × 3.\n3. Oblicz (5 + 4) × 3.", "1. 9.\n2. 17.\n3. 27.");
            if (title.Contains("Ułamki") || title.Contains("ułamkami")) return ("Dodając ułamki o różnych mianownikach, sprowadź je do wspólnego mianownika.", "1. 1/4 + 2/4 = 3/4.\n2. 1/2 + 1/3 = 3/6 + 2/6 = 5/6.", "1. 3/8 + 2/8.\n2. 2/5 + 1/10.\n3. 7/9 − 4/9.", "1. 5/8.\n2. 1/2.\n3. 1/3.");
            if (title == "Liczby dziesiętne") return ("Dodając i odejmując liczby dziesiętne, podpisuj przecinki pod przecinkami i uzupełnij brakujące miejsca zerami.", "1. 2,75 + 1,25 = 4,00.\n2. 5,40 − 2,15 = 3,25.", "1. 3,25 + 4,75.\n2. 7,50 − 2,30.\n3. 0,8 + 0,05.", "1. 8,00.\n2. 5,20.\n3. 0,85.");
            if (title.Contains("mieszane")) return ("Zamieniając liczbę mieszaną na ułamek niewłaściwy, pomnóż część całkowitą przez mianownik i dodaj licznik.", "1. 2 1/3 = 7/3.\n2. 7/3 = 2 1/3.", "1. Zamień 3 1/4 na ułamek.\n2. Zamień 11/4 na liczbę mieszaną.\n3. Zamień 9/2.", "1. 13/4.\n2. 2 3/4.\n3. 4 1/2.");
            if (title.Contains("dziesiętnych")) return ("W mnożeniu dziesiętnym mnożysz liczby bez przecinków, a przecinek stawiasz według sumy miejsc po przecinku.", "1. 1,5 × 10 = 15.\n2. 2,4 × 3 = 7,2.", "1. 0,7 × 10.\n2. 1,2 × 4.\n3. 18,4 ÷ 4.", "1. 7.\n2. 4,8.\n3. 4,6.");
            if (title.Contains("Procent")) return ("1% to jedna setna całości; procent zamieniamy na ułamek dziesiętny lub zwykły.", "1. 25% = 25/100 = 1/4.\n2. 50% liczby 80 = 40.", "1. Zamień 75% na ułamek.\n2. Oblicz 10% z 200.\n3. Oblicz 25% z 40.", "1. 3/4.\n2. 20.\n3. 10.");
            if (title.Contains("Trójkąty") || title.Contains("czworokąty")) return ("Suma kątów trójkąta wynosi 180°, a czworokąta 360°.", "1. Trójkąt o kątach 50°, 60° i 70° jest prawidłowy.\n2. Trapez i równoległobok są czworokątami.", "1. Trzeci kąt trójkąta ma 50° i 60°. Ile ma trzeci?\n2. Nazwij trójkąt o wszystkich bokach równych.\n3. Ile wynosi suma kątów czworokąta?", "1. 70°.\n2. Równoboczny.\n3. 360°.");
            if (title.Contains("Pola")) return ("Pole trójkąta jest połową iloczynu podstawy i wysokości opuszczonej na tę podstawę.", "1. 8 × 5 ÷ 2 = 20.\n2. Pole prostokąta 6 × 4 = 24.", "1. Pole kwadratu o boku 9 cm.\n2. Pole trójkąta o podstawie 10 cm i wysokości 6 cm.\n3. Pole prostokąta 8 cm × 3 cm.", "1. 81 cm².\n2. 30 cm².\n3. 24 cm².");
            if (title.Contains("Objętość")) return ("Objętość prostopadłościanu obliczamy, mnożąc długość, szerokość i wysokość.", "1. 3 × 4 × 5 = 60 cm³.\n2. Sześcian o krawędzi 2 cm ma objętość 8 cm³.", "1. Prostopadłościan 5 cm × 4 cm × 2 cm.\n2. Sześcian o krawędzi 3 cm.\n3. Z ilu centymetrów sześciennych składa się 2 dm³?", "1. 40 cm³.\n2. 27 cm³.\n3. 2000 cm³.");
            return ("Średnia arytmetyczna to suma danych podzielona przez ich liczbę.", "1. Średnia 4, 6 i 8 = 18 ÷ 3 = 6.\n2. Na wykresie największy słupek przedstawia największą wartość.", "1. Średnia liczb 5 i 9.\n2. Średnia 2, 4 i 6.\n3. Odczytaj najczęściej występującą wartość z tabeli.", "1. 7.\n2. 4.\n3. Wartość o największej liczności.");
        }

        if (grade == 6)
        {
            if (title.Contains("całkowite")) return ("Liczba ujemna jest mniejsza od zera; na osi liczbowej większa liczba leży bardziej na prawo.", "1. −5 < −2 < 3.\n2. |−7| = 7.", "1. Uporządkuj −4, 2, −1.\n2. Oblicz wartość bezwzględną −9.\n3. Porównaj −3 i −8.", "1. −4, −1, 2.\n2. 9.\n3. −3 > −8.");
            if (title.Contains("Działania")) return ("Dodając różne znaki, porównaj wartości bezwzględne i zachowaj znak liczby o większej wartości.", "1. −4 + 7 = 3.\n2. 5 − 9 = −4.", "1. −6 + 10.\n2. 3 − 11.\n3. −8 + (−5).", "1. 4.\n2. −8.\n3. −13.");
            if (title.Contains("Ułamki") || title.Contains("dziesiętne")) return ("Liczbę dziesiętną zamienia się na ułamek przez zapisanie liczby bez przecinka nad odpowiednią potęgą dziesiątki.", "1. 0,6 = 6/10 = 3/5.\n2. 1/4 = 0,25.", "1. Zamień 0,75 na ułamek.\n2. Zamień 2/5 na liczbę dziesiętną.\n3. Oblicz 1,2 + 0,45.", "1. 3/4.\n2. 0,4.\n3. 1,65.");
            if (title.Contains("Procent")) return ("Procent liczby obliczamy, zamieniając procent na ułamek i mnożąc przez liczbę.", "1. 25% z 80 = 0,25 × 80 = 20.\n2. 10% z 350 = 35.", "1. Oblicz 50% z 64.\n2. Oblicz 20% z 150.\n3. Oblicz 125% z 40.", "1. 32.\n2. 30.\n3. 50.");
            if (title.Contains("Prędkość")) return ("Droga to iloczyn prędkości i czasu; jednostki muszą być zgodne.", "1. 60 km/h × 2 h = 120 km.\n2. 100 km przez 2 h daje prędkość 50 km/h.", "1. 80 km/h przez 3 h.\n2. Droga 150 km w 3 h. Jaka prędkość?\n3. 45 km/h przez 20 minut.", "1. 240 km.\n2. 50 km/h.\n3. 15 km.");
            if (title.Contains("Wyrażenia")) return ("Po podstawieniu liczby w miejsce zmiennej wykonaj działania zgodnie z kolejnością.", "1. dla x = 5: 2x + 3 = 10 + 3 = 13.\n2. dla x = 2: x² + 1 = 5.", "1. Oblicz 3a − 4 dla a = 6.\n2. Oblicz x² dla x = 5.\n3. Oblicz 2n + 7 dla n = 9.", "1. 14.\n2. 25.\n3. 25.");
            if (title.Contains("Pola")) return ("Pole trapezu liczymy ze średniej podstaw pomnożonej przez wysokość: (a+b)×h/2.", "1. Trapez 6 i 4, h=5: (6+4)×5/2=25.\n2. Pole równoległoboku = a×h.", "1. Pole trapezu podstawy 8 i 6, wysokość 4.\n2. Pole równoległoboku podstawa 9, wysokość 5.\n3. Pole trójkąta 12×7/2.", "1. 28.\n2. 45.\n3. 42.");
            if (title.Contains("Bryły")) return ("Siatka bryły pokazuje wszystkie jej ściany po rozłożeniu na płaszczyźnie.", "1. Sześcian ma 6 ścian w kształcie kwadratów.\n2. Prostopadłościan ma 6 ścian w kształcie prostokątów lub kwadratów.", "1. Ile krawędzi ma sześcian?\n2. Ile wierzchołków ma prostopadłościan?\n3. Jaki kształt mają ściany boczne graniastosłupa trójkątnego?", "1. 12.\n2. 8.\n3. Prostokąty.");
            if (title.Contains("Objętość")) return ("Objętość graniastosłupa = pole podstawy × wysokość; wynik podaj w jednostkach sześciennych.", "1. Pole podstawy 12 cm² i wysokość 5 cm: V = 60 cm³.\n2. 1 l = 1000 cm³.", "1. Pole podstawy 20 cm², wysokość 6 cm.\n2. Zamień 5 l na cm³.\n3. Czy 1000 cm³ to 1 litr?", "1. 120 cm³.\n2. 5000 cm³.\n3. Tak.");
            return ("Obwód koła to 2πr, gdzie r jest promieniem, a średnica ma długość 2r.", "1. r = 5 cm, O = 10π cm.\n2. średnica 12 cm, r = 6 cm.", "1. Dla r=4 cm oblicz przybliżony obwód.\n2. Ile wynosi średnica przy r=7 cm?\n3. Jaki wzór opisuje obwód koła?", "1. około 25,12 cm.\n2. 14 cm.\n3. O = 2πr.");
        }

        if (grade == 7)
        {
            if (title.Contains("wymierne")) return ("Przy działaniach na liczbach wymiernych sprowadzaj ułamki do wspólnego mianownika i pilnuj znaków.", "1. −1/2 + 3/4 = −2/4 + 3/4 = 1/4.\n2. −3 × 4 = −12.", "1. −2/5 + 3/5.\n2. −6 − (−4).\n3. 1,5 − 2,25.", "1. 1/5.\n2. −2.\n3. −0,75.");
            if (title.Contains("Potęgi") || title.Contains("pierwiastki")) return ("Potęga to iloczyn jednakowych czynników, a pierwiastek kwadratowy wskazuje liczbę, która po podniesieniu do kwadratu daje wartość podpierwiastkową.", "1. 5² = 25.\n2. √25 = 5, bo 5² = 25.", "1. Oblicz 4³.\n2. Oblicz √64.\n3. Oblicz 2⁵.", "1. 64.\n2. 8.\n3. 32.");
            if (title.Contains("Wyrażenia")) return ("Redukcja polega na dodaniu wyrazów podobnych: liczby z liczbami i zmienne tej samej potęgi ze sobą.", "1. 3x + 2x − 5 = 5x − 5.\n2. 4a − 2a + 7 = 2a + 7.", "1. Zredukuj 5y + 2y − 4.\n2. 3a + 2b − a.\n3. 2(x + 3).", "1. 7y − 4.\n2. 2a + 2b.\n3. 2x + 6.");
            if (title.Contains("Równania")) return ("W równaniu wykonuj takie same przekształcenia po obu stronach i na końcu sprawdź rozwiązanie.", "1. 2x + 3 = 11: 2x = 8, x = 4.\n2. Sprawdzenie: 2 × 4 + 3 = 11.", "1. 3x − 6 = 12.\n2. 5x + 2 = 27.\n3. x/3 = 6.", "1. x = 6.\n2. x = 5.\n3. x = 18.");
            if (title.Contains("Nierówności")) return ("Nierówność rozwiązujemy podobnie jak równanie; przy mnożeniu lub dzieleniu przez liczbę ujemną zmieniamy kierunek znaku.", "1. x + 2 > 5: x > 3.\n2. −2x < 6: x > −3.", "1. x + 5 < 9.\n2. 2x ≥ 8.\n3. −x > 4.", "1. x < 4.\n2. x ≥ 4.\n3. x < −4.");
            if (title.Contains("Proporcjonalność")) return ("W proporcji iloczyn wyrazów skrajnych równa się iloczynowi wyrazów środkowych.", "1. 3 kg kosztuje 12 zł, więc 5 kg kosztuje 20 zł.\n2. 2/5 = 8/x, więc x = 20.", "1. 4 zeszyty kosztują 16 zł. Ile 7?\n2. 6 robotników robi pracę w 10 dni. Ile 3 robotników?\n3. Rozłóż proporcję 3/4 = x/20.", "1. 28 zł.\n2. 20 dni.\n3. x = 15.");
            if (title.Contains("kątów")) return ("Kąty przyległe tworzą linię prostą i mają 180°; kąty wierzchołkowe mają równe miary.", "1. Jeśli jeden kąt przyległy ma 70°, drugi ma 110°.\n2. Kąty wierzchołkowe mają po 45°.", "1. Jeden kąt przyległy ma 65°. Drugi?\n2. Jeden z kątów wierzchołkowych ma 80°. Drugi?\n3. Suma kątów na prostej?", "1. 115°.\n2. 80°.\n3. 180°.");
            if (title.Contains("Trójkąty")) return ("Trójkąty przystające mają odpowiednie boki i kąty tej samej długości lub miary.", "1. Trójkąty z trzema parami równych boków są przystające.\n2. Suma kątów trójkąta wynosi 180°.", "1. Dwa trójkąty mają 3 boki tej samej długości. Czy są przystające?\n2. Ile wynosi trzeci kąt dla 60° i 50°?\n3. Nazwij bok naprzeciw kąta prostego.", "1. Tak.\n2. 70°.\n3. Przeciwprostokątna.");
            if (title.Contains("Własności")) return ("W czworokącie suma kątów wynosi 360°, a przekątne mają różne własności zależnie od typu figury.", "1. W prostokącie przekątne mają równe długości.\n2. W równoległoboku przekątne dzielą się na połowy.", "1. Suma kątów czworokąta.\n2. Ile osi symetrii ma kwadrat?\n3. Czy prostokąt jest równoległobokiem?", "1. 360°.\n2. 4.\n3. Tak.");
            return ("Prawdopodobieństwo zdarzenia to liczba sprzyjających wyników przez liczbę wszystkich możliwych wyników.", "1. Prawdopodobieństwo orła = 1/2.\n2. Średnia 4, 6 i 8 = 6.", "1. Rzut kostką — prawdopodobieństwo szóstki.\n2. Średnia liczb 3, 5 i 7.\n3. Mediana liczb 2, 5 i 9.", "1. 1/6.\n2. 5.\n3. 5.");
        }

        if (grade == 8)
        {
            if (title.Contains("Pierwiastki") || title.Contains("potęgi")) return ("Potęgi o tej samej podstawie mnożymy, dodając wykładniki, a dzielimy, odejmując wykładniki.", "1. 10³ = 1000.\n2. √49 = 7.\n3. 2³ × 2² = 2⁵ = 32.", "1. Oblicz 10⁴.\n2. Oblicz √81.\n3. Oblicz 3² × 3³.", "1. 10 000.\n2. 9.\n3. 243.");
            if (title.Contains("Wyrażenia")) return ("Wzór skróconego mnożenia (a+b)² = a² + 2ab + b² stosuje się bez wykonywania każdego mnożenia osobno.", "1. (x+3)² = x² + 6x + 9.\n2. (a−b)(a+b) = a² − b².", "1. Rozwiń (x+5)².\n2. Rozłóż x²−16.\n3. Rozłóż 4x²−9.", "1. x²+10x+25.\n2. (x−4)(x+4).\n3. (2x−3)(2x+3).");
            if (title.Contains("Równania") || title.Contains("układy")) return ("Układ równań rozwiązujemy metodą podstawiania lub przeciwnych współczynników.", "1. x+y=5 i x−y=1 daje x=3, y=2.\n2. Sprawdzenie: 3+2=5 i 3−2=1.", "1. Rozwiąż x+y=8 i x−y=2.\n2. Rozwiąż y=2x i x+y=9.\n3. Rozwiąż 2x+y=7 i y=x+1.", "1. x=5, y=3.\n2. x=3, y=6.\n3. x=2, y=3.");
            if (title.Contains("Funkcje")) return ("W funkcji y=ax+b współczynnik a określa kierunek i nachylenie, a b punkt przecięcia z osią y.", "1. y=2x+1 dla x=0 daje y=1.\n2. dla x=2 daje y=5.", "1. Oblicz y=3x−2 dla x=4.\n2. Czy wykres y=−x przecina punkt (2,−2)?\n3. Podaj punkt przecięcia y=2x+1 z osią y.", "1. y=10.\n2. Tak.\n3. (0,1).");
            if (title.Contains("Proporcjonalność")) return ("Wprost: iloraz wartości jest stały. Odwrotnie: iloczyn wartości jest stały.", "1. 2 godziny × 60 km/h = 120 km.\n2. Przy stałej drodze czas rośnie, gdy prędkość maleje.", "1. 3 kg ceny 24 zł. Ile 5 kg?\n2. 4 pracowników robi 10 dni. Ile 8 pracowników, jeśli wprost?\n3. Czy liczba pracowników i czas mogą być odwrotnie proporcjonalne?", "1. 40 zł.\n2. 5 dni.\n3. Tak.");
            if (title.Contains("Podobieństwo")) return ("Figury podobne mają tę samą proporcję boków i równe kąty odpowiadające.", "1. Skala 2:1 zwiększa długości dwukrotnie.\n2. Boki 3 i 6 są w skali 1:2.", "1. Bok 5 cm w skali 3:1.\n2. Trójkąt podobny do trójkąta 3,4,5 w skali 2. Jakie boki?\n3. Czy skala 1:2 pomniejsza figurę?", "1. 15 cm.\n2. 6,8,10.\n3. Tak.");
            if (title.Contains("Pitagorasa")) return ("W trójkącie prostokątnym suma kwadratów przyprostokątnych równa się kwadratowi przeciwprostokątnej.", "1. 3² + 4² = 5².\n2. Trójkąt o bokach 6,8,10 jest prostokątny.", "1. Przyprostokątne 5 i 12. Oblicz przeciwprostokątną.\n2. Czy 6,8,10 spełnia twierdzenie?\n3. Oblicz brakującą przyprostokątną dla 9 i 15?", "1. 13.\n2. Tak.\n3. √144 = 12.");
            if (title.Contains("Bryły")) return ("Dla walca objętość liczymy jako V=πr²h, a dla ostrosłupa jako jedna trzecia pola podstawy razy wysokość.", "1. Walec r=3, h=10: V≈90π.\n2. Ostrosłup o polu podstawy 20 i wysokości 9 ma V=60.", "1. Walec r=2, h=5.\n2. Ostrosłup pole podstawy 30, wysokość 6.\n3. Ile ścian bocznych ma ostrosłup czworokątny?", "1. 20π.\n2. 60.\n3. 4.");
            if (title.Contains("Statystyka")) return ("Rozkład danych opisujemy średnią, medianą, dominantą i zakresem.", "1. Średnia 2,4,6 = 4.\n2. Mediana 2,5,9 = 5.", "1. Średnia 3,7,8.\n2. Mediana 1,4,7,10.\n3. Dominanta 2,3,3,5.", "1. 6.\n2. 5,5.\n3. 3.");
            return ("Na egzaminie najpierw odczytaj polecenie i dane, wybierz strategię, wykonaj obliczenia i sprawdź jednostkę oraz sens wyniku.", "1. Zadanie zamknięte: sprawdź wszystkie odpowiedzi i odrzuć sprzeczne.\n2. Zadanie otwarte: zapisuj dane, wzór i obliczenia.", "1. Oblicz 3² + 4².\n2. Rozwiąż 2x+6=18.\n3. Pole trójkąta o podstawie 10 i wysokości 6.", "1. 25.\n2. x=6.\n3. 30.");
        }

        return ("Wypisz dane, wykonaj obliczenia krok po kroku i sprawdź wynik.", "1. Wykonaj działanie zgodnie z kolejnością działań.\n2. Sprawdź wynik działaniem odwrotnym.", "1. Oblicz przykład podstawowy.\n2. Oblicz przykład z zastosowaniem.\n3. Sprawdź jednostkę wyniku.", "1. Wynik zależy od danych.\n2. Wynik powinien być zgodny z prawami działań.\n3. Wynik musi mieć poprawną jednostkę.");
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
