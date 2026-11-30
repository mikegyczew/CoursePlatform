namespace Backend.Data;

internal sealed record MathCurriculumExtension(
    string Title,
    string Description,
    string Example,
    string Practice,
    string Answers);

internal static class MathCurriculumExtensions
{
    public static IReadOnlyList<MathCurriculumExtension> ForGrade(int grade) =>
        grade switch
        {
            1 => GradeOne,
            2 => GradeTwo,
            3 => GradeThree,
            4 => GradeFour,
            5 => GradeFive,
            6 => GradeSix,
            7 => GradeSeven,
            8 => GradeEight,
            _ => throw new ArgumentOutOfRangeException(nameof(grade), grade, "Klasa musi mieścić się w zakresie 1–8.")
        };

    private static readonly MathCurriculumExtension[] GradeOne =
    [
        new("Orientacja przestrzenna", "Określanie położenia przedmiotów i wykonywanie prostych instrukcji ruchowych.", "Miś stoi między klockiem a piłką; po obrocie w prawo zmienia się punkt odniesienia.", "1. Połóż klocek na lewo od misia.\n2. Narysuj koło nad kwadratem.", "1. Klocek po lewej stronie misia.\n2. Koło nad kwadratem."),
        new("Klasyfikowanie i zbiory", "Grupowanie obiektów według koloru, kształtu, wielkości i wspólnych cech.", "Czerwone koła tworzą jeden zbiór, a niebieskie trójkąty drugi.", "1. Podziel klocki na czerwone i niebieskie.\n2. Wskaż element, który nie pasuje: koło, koło, trójkąt, koło.", "1. Dwa zbiory według koloru.\n2. Trójkąt."),
        new("Cyfry i zapis liczb", "Rozpoznawanie cyfr, zapisywanie liczb i łączenie zapisu z liczbą elementów.", "Liczbie 6 odpowiada sześć kropek: ● ● ● ● ● ●.", "1. Zapisz cyfrą liczbę siedem.\n2. Dorysuj tyle kropek, aby było ich 5: ● ● ●", "1. 7.\n2. Dwie kropki."),
        new("Rozkład liczb do 10", "Poznawanie różnych par składników tej samej liczby.", "7 = 5 + 2 = 4 + 3 = 6 + 1.", "1. Rozłóż 8 na dwa składniki: 5 + __.\n2. Podaj jedną inną parę składników liczby 8.", "1. 3.\n2. Na przykład 4 i 4."),
        new("Dopełnianie do 10", "Uzupełnianie liczby do dziesięciu i wykorzystywanie tej strategii w dodawaniu.", "8 + 5 = 8 + 2 + 3 = 13.", "1. Ile brakuje do 10 od 6?\n2. Oblicz 9 + 4, dopełniając do 10.", "1. 4.\n2. 13."),
        new("Rodziny działań", "Odkrywanie związku między dodawaniem i odejmowaniem oraz uzupełnianie okienek.", "4 + 3 = 7, więc 7 − 3 = 4.", "1. Uzupełnij: 6 + __ = 10.\n2. Uzupełnij: 9 − __ = 5.", "1. 4.\n2. 4."),
        new("Rysowanie figur i układanki", "Rysowanie figur, wskazywanie boków i wierzchołków oraz układanie obrazków.", "Trójkąt ma 3 boki; z dwóch trójkątów można ułożyć kwadrat.", "1. Narysuj trójkąt i zaznacz jego wierzchołek.\n2. Ile boków ma prostokąt?", "1. Dowolny poprawnie narysowany trójkąt z zaznaczonym wierzchołkiem.\n2. 4."),
        new("Długość, masa i pojemność", "Porównywanie długości, masy i pojemności oraz szacowanie wielkości.", "Wstążka 12 cm jest o 4 cm dłuższa od wstążki 8 cm.", "1. O ile 15 cm jest więcej niż 9 cm?\n2. Które naczynie pomieści więcej: kubek czy dzbanek?", "1. O 6 cm.\n2. Dzbanek."),
        new("Tabele i piktogramy", "Zbieranie prostych danych, odczytywanie tabel i porównywanie wyników.", "W tabeli 5 głosów na jabłko i 3 na gruszkę oznacza razem 8 głosów.", "1. Policz głosy: koty ●●●●, psy ●●. Ile głosów zebrano?\n2. Który wynik jest większy?", "1. 6 głosów.\n2. Koty."),
        new("Logika i matematyczne historie", "Szukanie reguł, rozwiązywanie zagadek i układanie własnych sposobów rozwiązania.", "W szeregu 2, 4, 6 kolejna liczba powstaje przez dodanie 2.", "1. Dokończ: 1, 3, 5, __.\n2. Masz 5 klocków i dostajesz jeszcze 2. Ile masz teraz?", "1. 7.\n2. 7 klocków.")
    ];

    private static readonly MathCurriculumExtension[] GradeTwo =
    [
        new("Liczby do 1000", "Liczenie setkami i dziesiątkami, porządkowanie liczb i wskazywanie sąsiadów.", "Liczba 436 składa się z 4 setek, 3 dziesiątek i 6 jedności.", "1. Podaj liczbę o 1 większą od 599.\n2. Uporządkuj: 408, 480, 84.", "1. 600.\n2. 84, 408, 480."),
        new("Dziesiątki i jedności", "Rozkładanie liczb na setki, dziesiątki i jedności.", "572 = 500 + 70 + 2.", "1. Rozłóż 348 na setki, dziesiątki i jedności.\n2. Jaką cyfrę dziesiątek ma 625?", "1. 300 + 40 + 8.\n2. 2."),
        new("Dodawanie i odejmowanie w pamięci", "Wybieranie wygodnej strategii obliczeń i szacowanie wyniku.", "48 + 27 = 48 + 2 + 25 = 75.", "1. Oblicz 36 + 19.\n2. Oblicz 82 − 38.", "1. 55.\n2. 44."),
        new("Mnożenie w układach", "Przedstawianie mnożenia za pomocą równych grup i prostokątnych układów.", "3 rzędy po 4 kropki to 3 × 4 = 12 kropek.", "1. Narysuj układ 2 rzędów po 5 kropek i oblicz iloczyn.\n2. Ile to 4 × 3?", "1. 10 kropek.\n2. 12."),
        new("Tabliczka mnożenia – strategie", "Ćwiczenie tabliczki mnożenia i wykorzystywanie przemienności.", "6 × 4 = 24, więc również 4 × 6 = 24.", "1. Oblicz 7 × 5.\n2. Oblicz 8 × 4.", "1. 35.\n2. 32."),
        new("Dzielenie z resztą", "Dzieleniu na równe grupy towarzyszy sprawdzanie wyniku mnożeniem.", "17 ÷ 5 = 3 r. 2, ponieważ 5 × 3 + 2 = 17.", "1. Podziel 22 cukierki na grupy po 5.\n2. Oblicz 19 ÷ 4.", "1. 4 grupy i 2 cukierki reszty.\n2. 4 r. 3."),
        new("Ułamki w codziennych sytuacjach", "Rozpoznawanie połówek, ćwiartek i równych części całości.", "Jedna z dwóch równych części to 1/2, a jedna z czterech to 1/4.", "1. Jaką częścią całości jest 1 z 4 równych kawałków?\n2. Ile połówek tworzy jedną całość?", "1. 1/4.\n2. 2."),
        new("Figury i symetria", "Rozpoznawanie figur, ich boków i wierzchołków oraz osi symetrii.", "Kwadrat ma 4 równe boki i 4 osie symetrii.", "1. Ile wierzchołków ma trójkąt?\n2. Czy prostokąt ma oś symetrii?", "1. 3.\n2. Tak."),
        new("Kalendarz i plan dnia", "Odczytywanie dat, dni tygodnia, godzin i czasu trwania zdarzeń.", "Od 9:00 do 10:30 mijają 1 godzina i 30 minut.", "1. Jaki dzień tygodnia następuje po środzie?\n2. Ile minut to pół godziny?", "1. Czwartek.\n2. 30 minut."),
        new("Dane i zagadki logiczne", "Odczytywanie prostych wykresów, porównywanie danych i wyjaśnianie reguł.", "Wyniki 4, 6 i 8 mają sumę 18.", "1. W tabeli są 4 koty i 7 psów. Ile jest zwierząt?\n2. Dokończ: 10, 20, 30, __.", "1. 11.\n2. 40.")
    ];

    private static readonly MathCurriculumExtension[] GradeThree =
    [
        new("Porównywanie i zaokrąglanie", "Porządkowanie liczb do 1000, szacowanie i zaokrąglanie do dziesiątek.", "347 zaokrąglone do dziesiątek to 350.", "1. Zaokrąglij 624 do dziesiątek.\n2. Wstaw znak: 809 __ 890.", "1. 620.\n2. <."),
        new("Dodawanie i odejmowanie pisemne", "Zapisywanie działań w kolumnach i sprawdzanie wyniku działaniem odwrotnym.", "358 + 276 = 634.", "1. Oblicz 427 + 185.\n2. Oblicz 700 − 268.", "1. 612.\n2. 432."),
        new("Tabliczka mnożenia i dzielenia – utrwalenie", "Utrwalanie zależności mnożenia i dzielenia oraz dzielenia z resztą.", "42 ÷ 6 = 7, bo 6 × 7 = 42.", "1. Oblicz 8 × 9.\n2. Oblicz 53 ÷ 6.", "1. 72.\n2. 8 r. 5."),
        new("Kolejność działań – ćwiczenia", "Stosowanie nawiasów i kolejności działań w krótkich wyrażeniach.", "6 + 4 × 3 = 18, ponieważ najpierw mnożymy.", "1. Oblicz 7 + 5 × 2.\n2. Oblicz (7 + 5) × 2.", "1. 17.\n2. 24."),
        new("Ułamki i równe części", "Porównywanie prostych ułamków i przedstawianie ich na rysunku.", "1/2 = 2/4, ponieważ obie liczby oznaczają tę samą część.", "1. Ile to 3 ćwiartki zapisane jako ułamek?\n2. Które jest większe: 1/2 czy 1/4?", "1. 3/4.\n2. 1/2."),
        new("Ułamki w zadaniach", "Wykorzystywanie ułamków do opisywania części zbioru i całości.", "1/4 z 12 elementów to 3 elementy.", "1. Ile wynosi połowa z 18?\n2. Ile wynosi 1/3 z 15?", "1. 9.\n2. 5."),
        new("Pole i obwód prostokąta", "Obliczanie pola przez mnożenie boków i obwodu przez dodawanie długości boków.", "Prostokąt 6 cm × 4 cm ma pole 24 cm² i obwód 20 cm.", "1. Oblicz pole prostokąta 8 cm × 3 cm.\n2. Oblicz obwód kwadratu o boku 6 cm.", "1. 24 cm².\n2. 24 cm."),
        new("Jednostki i zamiana miar", "Zamienianie prostych jednostek długości, masy, pojemności i czasu.", "2 m = 200 cm, a 3 kg = 3000 g.", "1. Zamień 5 m na cm.\n2. Zamień 2 l na ml.", "1. 500 cm.\n2. 2000 ml."),
        new("Ułamki dziesiętne w praktyce", "Odczytywanie prostych zapisów dziesiętnych, cen i pomiarów.", "1 zł 50 gr można zapisać jako 1,50 zł.", "1. Zapisz 2 zł 75 gr w złotych.\n2. Która liczba jest większa: 0,7 czy 0,5?", "1. 2,75 zł.\n2. 0,7."),
        new("Wykresy i rozwiązywanie problemów", "Odczytywanie danych, szukanie różnic i prezentowanie rozumowania.", "Wartości 12, 8 i 15 mają sumę 35, a największa to 15.", "1. W klasie są 14 dziewczynki i 12 chłopców. Ile jest uczniów?\n2. O ile 31 jest większe od 19?", "1. 26 uczniów.\n2. O 12.")
    ];

    private static readonly MathCurriculumExtension[] GradeFour =
    [
        new("Liczby naturalne i wartość cyfr", "Odczytywanie dużych liczb oraz rozpoznawanie wartości pozycyjnej cyfr.", "W liczbie 572 418 cyfra 7 oznacza 70 000.", "1. Jaka jest wartość cyfry 4 w 246 810?\n2. Zapisz cyframi: 305 tysięcy 27.", "1. 40 000.\n2. 305 027."),
        new("Działania i szacowanie", "Szacowanie wyników i sprawdzanie dodawania oraz odejmowania.", "398 + 205 można oszacować jako 400 + 200 = 600.", "1. Oszacuj 591 + 312, zaokrąglając do setek.\n2. Oblicz dokładnie 591 + 312.", "1. Około 900.\n2. 903."),
        new("Podzielność i wielokrotności", "Rozpoznawanie wielokrotności oraz prostych cech podzielności.", "Liczby podzielne przez 5 kończą się cyfrą 0 lub 5.", "1. Czy 45 jest podzielne przez 5?\n2. Wypisz dwie wielokrotności liczby 6.", "1. Tak.\n2. Na przykład 12 i 18."),
        new("Kolejność działań i nawiasy", "Obliczanie wyrażeń z nawiasami i kilkoma rodzajami działań.", "40 − (6 + 4) × 3 = 10.", "1. Oblicz 18 + 4 × 5.\n2. Oblicz (18 + 4) × 5.", "1. 38.\n2. 110."),
        new("Ułamki: skracanie i rozszerzanie", "Rozpoznawanie ułamków równoważnych i skracanie przez wspólny dzielnik.", "6/8 = 3/4 po skróceniu licznika i mianownika przez 2.", "1. Skróć 10/15.\n2. Rozszerz 2/3 przez 4.", "1. 2/3.\n2. 8/12."),
        new("Dodawanie i odejmowanie ułamków", "Dodawanie i odejmowanie ułamków o jednakowych mianownikach.", "2/7 + 3/7 = 5/7.", "1. Oblicz 3/8 + 2/8.\n2. Oblicz 7/10 − 4/10.", "1. 5/8.\n2. 3/10."),
        new("Liczby dziesiętne i pieniądze", "Porównywanie i wykonywanie prostych działań na liczbach dziesiętnych.", "3,45 zł + 2,20 zł = 5,65 zł.", "1. Oblicz 4,7 + 2,8.\n2. Oblicz 9,5 − 3,2.", "1. 7,5.\n2. 6,3."),
        new("Kąty i mierzenie", "Rozpoznawanie kątów, używanie kątomierza i porównywanie ich miar.", "Kąt 90° jest prosty, a kąt 45° jest ostry.", "1. Jakiego rodzaju jest kąt 120°?\n2. Ile stopni ma kąt prosty?", "1. Rozwarty.\n2. 90°."),
        new("Skala, plan i jednostki", "Odczytywanie skali planu oraz zamienianie jednostek długości i pola.", "W skali 1:100 odcinek 3 cm oznacza 300 cm, czyli 3 m.", "1. W skali 1:100 odcinek 5 cm oznacza ile metrów?\n2. Zamień 3 km na metry.", "1. 5 m.\n2. 3000 m."),
        new("Dane i zadania wieloetapowe", "Odczytywanie danych z tabel oraz planowanie obliczeń w kilku krokach.", "Zakupy za 12 zł i 8 zł z banknotu 50 zł dają 30 zł reszty.", "1. Oblicz resztę z 100 zł po zakupach za 36 zł i 27 zł.\n2. Znajdź średnią liczb 6, 8 i 10.", "1. 37 zł.\n2. 8.")
    ];

    private static readonly MathCurriculumExtension[] GradeFive =
    [
        new("Podzielność liczb i liczby pierwsze", "Rozkładanie liczb na czynniki oraz rozpoznawanie liczb pierwszych i złożonych.", "18 = 2 × 3 × 3, a liczba 13 jest pierwsza.", "1. Rozłóż 24 na czynniki pierwsze.\n2. Czy 21 jest liczbą pierwszą?", "1. 2 × 2 × 2 × 3.\n2. Nie, 21 = 3 × 7."),
        new("Działania na ułamkach zwykłych", "Dodawanie i odejmowanie ułamków o różnych mianownikach.", "1/2 + 1/3 = 3/6 + 2/6 = 5/6.", "1. Oblicz 1/4 + 1/2.\n2. Oblicz 5/6 − 1/3.", "1. 3/4.\n2. 1/2."),
        new("Mnożenie i dzielenie ułamków", "Mnożenie ułamków oraz dzielenie przez ułamek w prostych przykładach.", "2/3 × 3/4 = 6/12 = 1/2.", "1. Oblicz 2/5 × 3/4.\n2. Oblicz 1/2 ÷ 1/4.", "1. 3/10.\n2. 2."),
        new("Działania na liczbach dziesiętnych", "Wykonywanie czterech działań na liczbach dziesiętnych.", "2,4 × 3 = 7,2.", "1. Oblicz 4,35 + 2,8.\n2. Oblicz 12,6 ÷ 3.", "1. 7,15.\n2. 4,2."),
        new("Procenty w codziennym życiu", "Interpretowanie procentu jako części całości i obliczanie prostych procentów.", "25% z 80 to 80 ÷ 4 = 20.", "1. Oblicz 10% z 250.\n2. Oblicz 50% z 36.", "1. 25.\n2. 18."),
        new("Kąty i wielokąty", "Klasyfikowanie trójkątów i czworokątów oraz korzystanie z sumy kątów.", "Suma kątów w trójkącie wynosi 180°.", "1. Dwa kąty trójkąta mają 50° i 60°. Oblicz trzeci.\n2. Ile wynosi suma kątów czworokąta?", "1. 70°.\n2. 360°."),
        new("Pole równoległoboku i trójkąta", "Dobieranie wzoru na pole do kształtu figury i zapisywanie jednostek kwadratowych.", "Pole trójkąta o podstawie 10 cm i wysokości 6 cm wynosi 30 cm².", "1. Oblicz pole równoległoboku o podstawie 8 cm i wysokości 5 cm.\n2. Oblicz pole trójkąta o podstawie 12 cm i wysokości 4 cm.", "1. 40 cm².\n2. 24 cm²."),
        new("Objętość i jednostki sześcienne", "Obliczanie objętości prostopadłościanu i przeliczanie prostych jednostek.", "Bryła 3 cm × 4 cm × 5 cm ma objętość 60 cm³.", "1. Oblicz objętość bryły 2 cm × 6 cm × 4 cm.\n2. Ile cm³ to 2 dm³?", "1. 48 cm³.\n2. 2000 cm³."),
        new("Układ współrzędnych i skala", "Odczytywanie położenia punktów w pierwszej ćwiartce i prostych planów.", "Punkt A(3, 2) leży 3 jednostki w prawo i 2 do góry.", "1. Jakie współrzędne ma punkt 4 w prawo i 1 do góry?\n2. W skali 1:1000 ile metrów oznacza 2 cm?", "1. (4, 1).\n2. 20 m."),
        new("Średnia, tabele i zadania", "Obliczanie średniej arytmetycznej i wyciąganie wniosków z danych.", "Średnia liczb 4, 6 i 8 to (4 + 6 + 8) ÷ 3 = 6.", "1. Oblicz średnią liczb 5, 7, 9 i 11.\n2. Mediana uporządkowanych liczb 2, 4, 8 to?", "1. 8.\n2. 4.")
    ];

    private static readonly MathCurriculumExtension[] GradeSix =
    [
        new("Ułamki zwykłe i liczby mieszane", "Wykonywanie działań na ułamkach i liczbach mieszanych.", "1 1/2 + 3/4 = 6/4 + 3/4 = 2 1/4.", "1. Oblicz 2/3 + 1/6.\n2. Oblicz 2 1/4 − 3/4.", "1. 5/6.\n2. 1 1/2."),
        new("Liczby ujemne na osi", "Porównywanie liczb ujemnych i opisywanie zmian temperatury oraz poziomu.", "−7 < −2, bo −7 leży bardziej na lewo na osi.", "1. Wstaw znak: −4 __ −9.\n2. Temperatura wzrosła z −3°C o 8°C. Ile wynosi teraz?", "1. >.\n2. 5°C."),
        new("Procenty i obniżki", "Obliczanie procentu liczby, podwyżek i obniżek w praktycznych zadaniach.", "20% z 150 zł to 30 zł, więc cena po obniżce wynosi 120 zł.", "1. Oblicz 15% z 200.\n2. Kurtka kosztuje 240 zł. Ile wynosi cena po obniżce o 25%?", "1. 30.\n2. 180 zł."),
        new("Wyrażenia algebraiczne", "Zapisywanie zależności za pomocą liter i porządkowanie prostych wyrażeń.", "Dla x = 4 wartość 3x + 2 wynosi 14.", "1. Oblicz 5a − 3 dla a = 4.\n2. Uprość 2x + 3x.", "1. 17.\n2. 5x."),
        new("Równania i niewiadoma", "Rozwiązywanie prostych równań przez wykonywanie działań odwrotnych.", "x + 7 = 19, więc x = 12.", "1. Rozwiąż x − 8 = 15.\n2. Rozwiąż 4x = 28.", "1. x = 23.\n2. x = 7."),
        new("Proporcje i skala", "Rozpoznawanie proporcjonalności i stosowanie skali do obliczeń.", "Jeśli 2 zeszyty kosztują 12 zł, to 5 kosztuje 30 zł.", "1. 3 kg jabłek kosztują 18 zł. Ile kosztuje 5 kg?\n2. Na planie 1:200 ściana ma 4 cm. Jaka jest jej rzeczywista długość?", "1. 30 zł.\n2. 8 m."),
        new("Pola figur", "Stosowanie wzorów na pola trójkąta, równoległoboku i trapezu.", "Pole trapezu o podstawach 6 cm i 10 cm oraz wysokości 4 cm to 32 cm².", "1. Oblicz pole trójkąta: a = 9 cm, h = 6 cm.\n2. Oblicz pole trapezu: a = 5 cm, b = 9 cm, h = 3 cm.", "1. 27 cm².\n2. 21 cm²."),
        new("Graniastosłupy i siatki", "Rozpoznawanie ścian, krawędzi i wierzchołków graniastosłupów.", "Graniastosłup trójkątny ma 5 ścian, 9 krawędzi i 6 wierzchołków.", "1. Ile ścian bocznych ma graniastosłup pięciokątny?\n2. Ile wierzchołków ma graniastosłup czworokątny?", "1. 5.\n2. 8."),
        new("Droga i czas – zadania praktyczne", "Wykorzystywanie zależności droga = prędkość × czas i zamiana jednostek.", "Rowerzysta jadący 12 km/h przez 2,5 h pokona 30 km.", "1. Samochód jedzie 70 km/h przez 3 h. Jaki dystans pokona?\n2. 120 km pokonano w 2 h. Jaka była średnia prędkość?", "1. 210 km.\n2. 60 km/h."),
        new("Statystyka i prawdopodobieństwo", "Odczytywanie średniej i opisywanie prostych zdarzeń losowych.", "W woreczku z 3 czerwonymi i 1 niebieską kulą szansa na czerwoną wynosi 3/4.", "1. Oblicz średnią liczb 6, 8, 10, 12.\n2. Rzucamy zwykłą kostką. Jakie jest prawdopodobieństwo wyrzucenia 6?", "1. 9.\n2. 1/6.")
    ];

    private static readonly MathCurriculumExtension[] GradeSeven =
    [
        new("Liczby wymierne i oś liczbowa", "Porównywanie ułamków, liczb dziesiętnych i liczb ujemnych.", "−3/4 < −1/2, ponieważ −0,75 leży na lewo od −0,5.", "1. Uporządkuj rosnąco: −2, 1/2, −1.\n2. Oblicz −3 + 8.", "1. −2, −1, 1/2.\n2. 5."),
        new("Potęgi i pierwiastki – zadania", "Stosowanie definicji potęgi i obliczanie pierwiastków z kwadratów liczb.", "3⁴ = 81, a √81 = 9.", "1. Oblicz 2⁵.\n2. Oblicz √144.", "1. 32.\n2. 12."),
        new("Procenty, zmiany i lokaty", "Obliczanie zmian procentowych, rabatów i prostego oprocentowania.", "Cena 200 zł po obniżce o 15% wynosi 170 zł.", "1. Zwiększ 80 o 25%.\n2. Obniż 360 zł o 10%.", "1. 100.\n2. 324 zł."),
        new("Wyrażenia algebraiczne i wzory", "Redukowanie wyrazów podobnych, mnożenie nawiasów i przekształcanie wzorów.", "4x + 3 − 2x = 2x + 3.", "1. Uprość 5a − 2 + 3a + 7.\n2. Oblicz 2(x + 4) dla x = 3.", "1. 8a + 5.\n2. 14."),
        new("Równania liniowe – utrwalenie", "Rozwiązywanie równań przez wykonywanie tych samych działań po obu stronach.", "3x − 5 = 16, więc 3x = 21 i x = 7.", "1. Rozwiąż 2x + 9 = 25.\n2. Rozwiąż 5(x − 1) = 20.", "1. x = 8.\n2. x = 5."),
        new("Nierówności i przedziały", "Rozwiązywanie nierówności i zapisywanie zbioru rozwiązań.", "x + 4 < 10 oznacza x < 6.", "1. Rozwiąż x − 3 ≥ 5.\n2. Rozwiąż 2x < 14.", "1. x ≥ 8.\n2. x < 7."),
        new("Proporcje i prędkość", "Rozwiązywanie proporcji oraz zadań o skali, drodze, czasie i tempie.", "Proporcja 3/5 = x/20 daje x = 12.", "1. Rozwiąż 4/7 = x/21.\n2. 150 km przejechano w 2,5 h. Jaka była średnia prędkość?", "1. x = 12.\n2. 60 km/h."),
        new("Kąty i proste", "Wykorzystywanie własności kątów przyległych, wierzchołkowych i przy prostych równoległych.", "Kąt przyległy do 125° ma 55°.", "1. Kąt wierzchołkowy do 68° ma ile stopni?\n2. Kąt przyległy do 42° ma ile stopni?", "1. 68°.\n2. 138°."),
        new("Trójkąty i przystawanie", "Klasyfikowanie trójkątów, korzystanie z sumy kątów i cech przystawania.", "Trójkąt o kątach 50° i 60° ma trzeci kąt równy 70°.", "1. Czy boki 3, 4, 8 mogą utworzyć trójkąt?\n2. Oblicz trzeci kąt trójkąta: 35° i 85°.", "1. Nie, bo 3 + 4 < 8.\n2. 60°."),
        new("Dane, średnia i prawdopodobieństwo", "Obliczanie średniej i mediany oraz opisywanie prostych szans.", "Dla danych 2, 3, 3, 8 mediana wynosi (3 + 3) ÷ 2 = 3.", "1. Oblicz średnią 4, 6 i 11.\n2. W woreczku są 2 białe i 6 czarnych kul. Jakie jest prawdopodobieństwo białej?", "1. 7.\n2. 1/4.")
    ];

    private static readonly MathCurriculumExtension[] GradeEight =
    [
        new("Potęgi, pierwiastki i zapis naukowy", "Upraszczanie działań na potęgach i zapisywanie bardzo dużych liczb.", "0,00045 = 4,5 × 10⁻⁴.", "1. Oblicz 2³ × 2⁴.\n2. Zapisz 3 200 000 w notacji naukowej.", "1. 128.\n2. 3,2 × 10⁶."),
        new("Wyrażenia i rozkład na czynniki", "Upraszczanie wyrażeń, stosowanie wzorów skróconego mnożenia i rozkładanie.", "(x + 3)² = x² + 6x + 9.", "1. Rozwiń (a − 4)².\n2. Rozłóż 6x + 18 na czynniki.", "1. a² − 8a + 16.\n2. 6(x + 3)."),
        new("Równania i zadania tekstowe", "Układanie równań do zadań i sprawdzanie wyniku w treści.", "Liczba powiększona o 7 jest równa 19: x + 7 = 19, x = 12.", "1. Dwie kolejne liczby mają sumę 41. Jakie to liczby?\n2. Rozwiąż 4x − 3 = 21.", "1. 20 i 21.\n2. x = 6."),
        new("Układy równań", "Rozwiązywanie układów dwóch równań i interpretowanie rozwiązania.", "x + y = 10 i x − y = 2 dają x = 6, y = 4.", "1. Rozwiąż: x + y = 9, x − y = 1.\n2. Sprawdź, czy (3, 2) spełnia x + y = 5.", "1. x = 5, y = 4.\n2. Tak."),
        new("Funkcje i wykresy", "Odczytywanie tabel, współrzędnych i wykresów funkcji liniowej.", "Dla y = 2x − 1 i x = 3 otrzymujemy y = 5.", "1. Oblicz y = 3x + 2 dla x = −1.\n2. Czy punkt (2, 5) leży na wykresie y = 2x + 1?", "1. y = −1.\n2. Tak."),
        new("Proporcjonalność i skala", "Rozpoznawanie proporcjonalności prostej i odwrotnej w praktycznych sytuacjach.", "Przy stałej drodze dwa razy większa prędkość oznacza dwa razy krótszy czas.", "1. 4 kg kosztują 28 zł. Ile kosztuje 7 kg?\n2. 6 osób wykonuje pracę w 8 dni. Ile dni potrzebuje 12 osób przy tym samym tempie?", "1. 49 zł.\n2. 4 dni."),
        new("Twierdzenie Pitagorasa – zadania", "Obliczanie długości boków trójkąta prostokątnego i sprawdzanie twierdzenia.", "Przyprostokątne 6 i 8 mają przeciwprostokątną 10, bo 6² + 8² = 10².", "1. Oblicz przeciwprostokątną przy przyprostokątnych 5 i 12.\n2. Oblicz brakującą przyprostokątną, gdy c = 13 i a = 5.", "1. 13.\n2. 12."),
        new("Geometria płaska i podobieństwo", "Wykorzystywanie własności trójkątów, wielokątów, okręgów i figur podobnych.", "Figury podobne w skali 3 mają obwody w stosunku 3:1.", "1. Bok 4 cm powiększono w skali 2,5. Jaka jest nowa długość?\n2. Oblicz sumę kątów pięciokąta.", "1. 10 cm.\n2. 540°."),
        new("Bryły, pole powierzchni i objętość", "Obliczanie pola powierzchni i objętości graniastosłupów oraz walców.", "Walec o promieniu 2 cm i wysokości 5 cm ma objętość 20π cm³.", "1. Oblicz objętość prostopadłościanu 3 × 4 × 8 cm.\n2. Oblicz objętość walca: r = 3 cm, h = 4 cm.", "1. 96 cm³.\n2. 36π cm³."),
        new("Statystyka i próbny egzamin", "Powtarzanie kluczowych umiejętności, interpretowanie danych i planowanie rozwiązań.", "Dane 3, 5, 5, 7 mają średnią 5 i medianę 5.", "1. Oblicz średnią 6, 8, 10, 12.\n2. Rzucamy kostką. Jakie jest prawdopodobieństwo wyniku większego niż 4?", "1. 9.\n2. 1/3.")
    ];
}
