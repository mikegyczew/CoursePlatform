namespace Backend.Data;

internal sealed record MathLessonTeachingContent(string Intuition, string Examples);

internal static class MathLessonTeaching
{
    public static MathLessonTeachingContent ForLesson(int grade, string title, string example)
    {
        var topic = title.ToLowerInvariant();
        if (grade <= 3)
        {
            return ForEarlyPrimary(grade, topic, example);
        }

        return ForUpperPrimary(grade, topic, example);
    }

    private static MathLessonTeachingContent ForEarlyPrimary(int grade, string topic, string example)
    {
        if (ContainsAny(topic, "orientacja", "kierunki", "położenie"))
        {
            return new(
                """
                ## Najpierw zobacz to oczami wyobraźni

                Wyobraź sobie, że miś siedzi na środku dywanu. Klocek leży **po jego lewej stronie**, piłka **po prawej**, a książka **przed nim**. To samo miejsce może wyglądać inaczej, gdy miś obróci się w drugą stronę — dlatego najpierw ustalamy, kto patrzy i gdzie jest jego przód.

                Słowa „nad”, „pod”, „między”, „blisko” i „daleko” opisują położenie. Kierunki można też zamienić na ruch: „dwa kroki do przodu, jeden w prawo”. W matematyce czytamy instrukcję po kolei i nie przeskakujemy żadnego kroku.

                **Zapamiętaj:** lewa i prawa strona zależą od punktu widzenia. „Nad stołem” opisuje położenie, a „przesuń klocek nad stół” jest poleceniem ruchu.
                """,
                """
                **Przykład 1 · droga misia**

                Miś stoi na starcie, patrzy w stronę okna. Idzie 2 pola do przodu, a potem 1 pole w lewo. Najpierw liczymy dwa pola w kierunku, w który patrzy miś; dopiero na końcu skręcamy w lewo.

                **Przykład 2 · ułóż obrazek**

                Połóż jabłko na środku kartki. Narysuj gruszkę **nad** jabłkiem i śliwkę **pod** jabłkiem. Jabłko jest punktem odniesienia, więc można sprawdzić, czy oba polecenia zostały wykonane poprawnie.
                """);
        }

        if (ContainsAny(topic, "klasyfik", "zbior", "sort"))
        {
            return new(
                """
                ## Jak matematycy porządkują świat?

                W koszyku leżą czerwone jabłka, zielone jabłka i żółte banany. Możemy zrobić grupy według **koloru**, a potem inaczej — według **rodzaju owocu**. Zasada zależy od tego, czego szukamy. Przed sortowaniem warto powiedzieć ją na głos: „układam według koloru”.

                Element pasuje do zbioru, jeśli ma wybraną cechę. Zielone jabłko należy jednocześnie do zbioru zielonych owoców i do zbioru jabłek. Czasem jeden przedmiot pasuje więc do więcej niż jednej grupy.

                **Porównywanie zbiorów:** ustawiamy elementy parami. Jeśli każdemu jabłku możemy dobrać gruszkę i żadne nie zostaje, zbiorów jest tyle samo. Jeśli coś zostanie, ta grupa ma więcej elementów.
                """,
                """
                **Przykład 1 · owoce w koszyku**

                Są 4 jabłka i 3 gruszki. Dobieramy po jednym owocu z każdej grupy: jabłko–gruszka, jabłko–gruszka, jabłko–gruszka. Zostało jedno jabłko, więc jabłek jest o 1 więcej.

                **Przykład 2 · znajdź zasadę**

                W grupie leżą 3 czerwone klocki i 2 niebieskie. Jeśli grupujemy według koloru, są dwie grupy. Jeśli według kształtu i wszystkie klocki są kwadratami, tworzymy jedną grupę kwadratów — mimo różnych kolorów.
                """);
        }

        if (ContainsAny(topic, "zaokrągl"))
        {
            return new(
                """
                ## Zaokrąglanie to podawanie bliskiej, łatwiejszej liczby

                Gdy nie potrzebujemy dokładnego wyniku, możemy go oszacować. Liczbę zaokrąglamy do najbliższej dziesiątki lub setki. Patrzymy na cyfrę po prawej stronie miejsca, do którego zaokrąglamy: 0–4 oznacza, że zostajemy przy wcześniejszej liczbie, a 5–9 — że przechodzimy do następnej.

                Na osi liczbowej wybieramy bliższego sąsiada. Jeśli liczba leży dokładnie w połowie, zgodnie ze szkolną regułą zaokrąglamy ją w górę.
                """,
                """
                **Przykład 1 · najbliższa dziesiątka**

                `347` leży między 340 a 350. Cyfra jedności to 7, więc wybieramy większą dziesiątkę: `347 ≈ 350`.

                **Przykład 2 · najbliższa setka**

                `624` leży między 600 a 700. Patrzymy na cyfrę dziesiątek — to 2, czyli mniej niż 5. Zostajemy przy 600: `624 ≈ 600`.
                """);
        }

        if (ContainsAny(topic, "do 1000", "dziesiątk", "wartość cyfr"))
        {
            return new(
                """
                ## Każde miejsce w liczbie ma swoją wartość

                W liczbie `436` cyfra 4 oznacza 4 setki, cyfra 3 — 3 dziesiątki, a cyfra 6 — 6 jedności. Rozkładamy ją tak: `436 = 400 + 30 + 6`. Ta sama cyfra może więc oznaczać inną wartość zależnie od miejsca.

                Na osi liczbowej liczby rosną, gdy przesuwamy się w prawo. Porównując liczby trzycyfrowe, najpierw sprawdź setki, potem dziesiątki, a na końcu jedności.
                """,
                """
                **Przykład 1 · budujemy liczbę**

                5 setek, 2 dziesiątki i 8 jedności to `500 + 20 + 8 = 528`.

                **Przykład 2 · porównujemy**

                Porównaj 408 i 480. Setki są równe: 4. Dziesiątki: 0 jest mniejsze od 8, więc `408 < 480`.
                """);
        }

        if (ContainsAny(topic, "kolejność działań"))
        {
            return new(
                """
                ## Kolejność działań to wspólna instrukcja czytania

                Umówiliśmy się, że najpierw liczymy działania w nawiasach, potem mnożenie i dzielenie, a na końcu dodawanie i odejmowanie. Dzięki temu każdy, kto zobaczy to samo wyrażenie, otrzyma ten sam wynik.

                Mnożenie nie jest „ważniejsze” od dodawania — po prostu wykonujemy je wcześniej. Jeśli dodawanie ma być pierwsze, zaznaczamy je nawiasem.
                """,
                """
                **Przykład 1 · bez nawiasu**

                `8 + 3 × 5`: najpierw mnożymy `3 × 5 = 15`, potem dodajemy `8 + 15 = 23`.

                **Przykład 2 · z nawiasem**

                `(8 + 3) × 5`: najpierw `8 + 3 = 11`, potem `11 × 5 = 55`. Nawias całkowicie zmienił kolejność.
                """);
        }

        if (ContainsAny(topic, "rodzin działań", "działania odwrotne"))
        {
            return new(
                """
                ## Dodawanie i odejmowanie pomagają sobie nawzajem

                Dodawanie łączy liczby, a odejmowanie pozwala wrócić do wcześniejszego składnika. Jeśli `4 + 3 = 7`, to wiemy też, że `7 − 3 = 4` i `7 − 4 = 3`.

                Taką grupę działań nazywamy rodziną działań. Jest przydatna, kiedy w działaniu brakuje jednej liczby — nie musimy zgadywać, możemy użyć działania odwrotnego.
                """,
                """
                **Przykład · brakujący składnik**

                Uzupełnij `6 + □ = 10`. Pytamy, ile brakuje od 6 do 10, czyli liczymy `10 − 6 = 4`. W okienku wpisujemy 4, a sprawdzenie to `6 + 4 = 10`.

                **Drugi przykład · sprawdzamy odejmowanie**

                Jeśli `9 − 5 = 4`, dodajemy `4 + 5`. Otrzymujemy 9, więc odejmowanie jest poprawne.
                """);
        }

        if (ContainsAny(topic, "zadania z treścią", "zadania tekstowe"))
        {
            return new(
                """
                ## Zamień opowieść na plan działania

                W zadaniu tekstowym nie zaczynamy od zgadywania działania. Najpierw przeczytaj pytanie, potem znajdź liczby i powiedz, co każda z nich oznacza. Zastanów się, czy coś przybywa, ubywa, jest dzielone po równo czy porównywane.

                Zapisz działanie, oblicz je i odpowiedz pełnym zdaniem. Na końcu sprawdź, czy wynik pasuje do historii i ma właściwą jednostkę.
                """,
                """
                **Przykład 1 · jabłka w koszyku**

                W koszyku były 4 jabłka. Dziecko dołożyło 3. Pytanie „ile jest teraz?” oznacza, że łączymy ilości: `4 + 3 = 7`. **W koszyku jest 7 jabłek.**

                **Przykład 2 · zakupy**

                Sok kosztuje 5 zł, a gruszka 2 zł. Razem kosztują `5 + 2 = 7 zł`. Jeśli płacisz 10 zł, reszta wynosi `10 − 7 = 3 zł`.
                """);
        }

        if (ContainsAny(topic, "odcinki", "łamane"))
        {
            return new(
                """
                ## Odcinek jest prostą drogą między dwoma punktami

                Odcinek ma początek i koniec, które nazywamy końcami odcinka. Łamana składa się z kilku odcinków połączonych końcami. Jej długość to suma długości wszystkich części.

                Mierząc linijką, ustaw jej zero dokładnie przy początku odcinka. Gdy zaczynasz pomiar od innej kreski, odejmij tę początkową wartość od końcowej.
                """,
                """
                **Przykład 1 · długość łamanej**

                Łamana ma trzy odcinki: 2 cm, 3 cm i 4 cm. Jej długość wynosi `2 + 3 + 4 = 9 cm`.

                **Przykład 2 · pomiar od innej kreski**

                Odcinek zaczyna się przy kresce 2 cm i kończy przy 7 cm. Ma długość `7 − 2 = 5 cm`.
                """);
        }

        if (ContainsAny(topic, "oś liczbowa"))
        {
            return new(
                """
                ## Oś liczbowa pokazuje, gdzie leżą liczby

                Na osi liczbowej każda kreska ma swoje miejsce, a liczby rosną w prawo. Równe odległości oznaczają równe kroki. Dzięki osi można zobaczyć, która liczba jest większa, jak daleko od siebie leżą liczby i do której dziesiątki jest bliżej.

                Przed zaznaczeniem liczby sprawdź, ile oznacza jeden krok. Odstęp może oznaczać jedność, dziesiątkę albo setkę.
                """,
                """
                **Przykład 1 · wskazujemy sąsiadów**

                Jeśli kreski oznaczają setki, liczba 350 leży w połowie drogi między 300 a 400.

                **Przykład 2 · zaokrąglamy na osi**

                Liczba 347 leży bliżej 350 niż 340, dlatego zaokrąglamy ją do dziesiątek: `347 ≈ 350`.
                """);
        }

        if (ContainsAny(topic, "dodawanie", "odejmowanie"))
        {
            return new(
                """
                ## Wybierz, czy łączysz, czy znajdujesz różnicę

                Dodawanie łączy ilości albo pokazuje, ile jest razem. Odejmowanie mówi, ile zostało lub o ile dwie liczby się różnią. W zadaniu tekstowym pomocne są pytania: „Czy coś dokładamy?” oraz „Czy coś zabieramy albo porównujemy?”.

                Przy zapisie pisemnym ustaw jedności pod jednościami, dziesiątki pod dziesiątkami i setki pod setkami. Dodawaj lub odejmuj jedną kolumnę naraz. Po obliczeniu sprawdź odejmowanie dodawaniem albo dodawanie odejmowaniem.
                """,
                """
                **Przykład 1 · dodawanie**

                `47 + 38`: dodajemy jedności `7 + 8 = 15`, zapisujemy 5 jedności i przenosimy jedną dziesiątkę. Potem `4 + 3 + 1 = 8` dziesiątek. Wynik to **85**.

                **Przykład 2 · odejmowanie**

                `82 − 38`: z 2 jedności nie odejmiemy 8, więc zamieniamy jedną dziesiątkę na 10 jedności. Teraz `12 − 8 = 4`, a `7 − 3 = 4` dziesiątki. Wynik to **44**.
                """);
        }

        if (ContainsAny(topic, "cyfry", "zapis liczb", "liczenie", "liczby do", "porównywanie"))
        {
            return new(
                """
                ## Liczba mówi, ile czegoś jest

                Połóż na stole po jednym klocku i licz: „jeden, dwa, trzy…”. Dotknięcie każdego klocka tylko raz pomaga niczego nie pominąć i nie policzyć dwa razy. **Ostatnia wypowiedziana liczba mówi, ile klocków jest razem.**

                Cyfra to znak, którym zapisujemy liczbę. Na przykład pięć jabłek można pokazać pięcioma obrazkami, powiedzieć „pięć” i zapisać cyfrą `5`. To trzy sposoby pokazania tej samej ilości.

                Gdy porównujesz liczby, zapytaj: „Która grupa ma więcej?”. Przy liczbach dwucyfrowych najpierw patrzymy na dziesiątki, a dopiero gdy są takie same — na jedności.
                """,
                """
                **Przykład 1 · liczymy owoce**

                Na talerzu są 3 jabłka i dokładamy 2 gruszki. Liczymy wszystkie owoce: 1, 2, 3, 4, 5. Razem jest **5 owoców**. Narysuj 5 kropek albo zapisz cyfrę `5`.

                **Przykład 2 · która liczba jest większa?**

                Porównaj 14 i 17. Obie liczby mają jedną dziesiątkę. Porównujemy jedności: 4 jest mniejsze od 7, więc `14 < 17`. Możesz to zobaczyć, dokładając do każdej liczby dziesięć klocków i porównując resztę.
                """);
        }

        if (ContainsAny(topic, "rozkład liczb", "składniki", "dopełnian"))
        {
            return new(
                """
                ## Jedna liczba może mieć kilka „przepisów”

                Liczba 8 klocków nie musi leżeć w jednym stosie. Możemy ułożyć 5 klocków na jednym talerzyku, a 3 na drugim. To zapis `8 = 5 + 3`. Możemy też rozłożyć je jako `4 + 4` albo `6 + 2`. Liczba klocków się nie zmieniła — zmienił się tylko podział.

                Rozkład przydaje się szczególnie przy dodawaniu. Jeśli chcemy policzyć `8 + 5`, rozdzielamy 5 na `2 + 3`. Dwa dokładamy do 8 i otrzymujemy pełną dziesiątkę; potem dokładamy pozostałe 3.

                **Ważne:** składniki po dodaniu muszą dać liczbę, którą rozkładamy. Po podziale zawsze możesz sprawdzić wynik, składając części z powrotem.
                """,
                """
                **Przykład 1 · rozkład jabłek**

                Osiem jabłek podzielono między dwa koszyki. Do pierwszego wkładamy 5, do drugiego 3: `5 + 3 = 8`. Inny równy podział to `4 + 4 = 8`.

                **Przykład 2 · skaczemy do dziesięciu**

                Oblicz `7 + 6`. Siódemce brakuje 3 do 10. Zabieramy więc 3 z szóstki; zostają 3. Teraz `7 + 3 = 10`, a `10 + 3 = 13`. Czyli `7 + 6 = 13`.
                """);
        }

        if (ContainsAny(topic, "dzielenie pisemne"))
        {
            return new(
                """
                ## Dzielenie pisemne wykonuje się w powtarzanych krokach

                Dzielimy od lewej strony. Ustalamy, ile razy dzielnik mieści się w rozpatrywanej liczbie, zapisujemy tę cyfrę ilorazu, mnożymy i odejmujemy. Potem sprowadzamy kolejną cyfrę. Reszta w każdym kroku musi być mniejsza od dzielnika.

                Na końcu sprawdź: iloraz razy dzielnik plus reszta musi dać dzielną.
                """,
                """
                **Przykład 1 · 84 ÷ 7**

                7 mieści się w 8 raz, zostaje 1. Sprowadzamy 4 i mamy 14. Siódemka mieści się w 14 dwa razy. Wynik to **12**; sprawdzenie: `12 × 7 = 84`.

                **Przykład 2 · 125 ÷ 5**

                5 mieści się w 12 dwa razy, zostaje 2. Sprowadzamy 5 i mamy 25. `25 ÷ 5 = 5`, więc wynik to **25**.
                """);
        }

        if (ContainsAny(topic, "mnożenie pisemne"))
        {
            return new(
                """
                ## Mnożenie pisemne to mnożenie każdej cyfry po kolei

                Mnożąc liczbę przez jedną cyfrę, zaczynamy od jedności. Jeśli wynik w kolumnie jest większy niż 9, zapisujemy jedności, a dziesiątkę przenosimy do następnej kolumny. Każde przeniesienie dodajemy do kolejnego iloczynu.

                Ustaw liczby równo w kolumnach. Po obliczeniu oszacuj wynik, żeby zauważyć ewentualny błąd w przeniesieniu.
                """,
                """
                **Przykład · 126 × 4**

                1. Jedności: `6 × 4 = 24` — zapisujemy 4, przenosimy 2 dziesiątki.
                2. Dziesiątki: `2 × 4 + 2 = 10` — zapisujemy 0, przenosimy 1 setkę.
                3. Setki: `1 × 4 + 1 = 5`.
                4. Wynik to **504**. Sprawdzenie: 126 + 126 + 126 + 126 = 504.

                **Drugi przykład · 205 × 3**

                `5 × 3 = 15`: zapisujemy 5 i przenosimy 1 dziesiątkę. `0 × 3 + 1 = 1`, a `2 × 3 = 6`. Wynik to **615**.
                """);
        }

        if (ContainsAny(topic, "mnożenie", "dzielenie"))
        {
            return new(
                """
                ## Mnożenie i dzielenie są działaniami odwrotnymi

                Mnożenie tworzy równe grupy. Dzielenie pyta, ile elementów przypada na każdą grupę albo ile grup można utworzyć. Jeśli znamy tabliczkę mnożenia, możemy dzięki niej szybko sprawdzić dzielenie.

                Przy dzieleniu z resztą reszta nie może być tak duża jak dzielnik. Jeśli jest, można utworzyć jeszcze jedną pełną grupę.
                """,
                """
                **Przykład 1 · sprawdzamy dzielenie**

                `42 ÷ 6 = 7`, ponieważ `6 × 7 = 42`. Mnożenie potwierdza wynik.

                **Przykład 2 · reszta**

                `53 ÷ 6`: sześć mieści się w 53 osiem razy, bo `6 × 8 = 48`. Zostaje `53 − 48 = 5`. Wynik to `8 r. 5`; reszta 5 jest mniejsza od dzielnika 6.
                """);
        }

        if (ContainsAny(topic, "dodawanie"))
        {
            return new(
                """
                ## Dodawanie to łączenie

                Masz 3 jabłka, a kolega daje ci jeszcze 2. Zamiast zaczynać liczenie od początku, możesz powiedzieć: „mam 3… dokładam 2: 4, 5”. Znak `+` mówi, że łączymy ilości; znak `=` oznacza, że obie strony pokazują tę samą liczbę.

                Przy większych liczbach wygodnie jest najpierw zrobić pełną dziesiątkę. To trochę jak pakowanie jabłek do pudełek po 10 — pełne pudełko łatwo policzyć, a potem dodajesz resztę.

                **Sprawdzenie:** zamień kolejność składników. `3 + 2` i `2 + 3` dają tyle samo.
                """,
                """
                **Przykład 1 · dokładamy owoce**

                W koszyku leży 6 jabłek. Dokładamy 3 gruszki. Liczymy dalej od 6: 7, 8, 9. `6 + 3 = 9`, więc w koszyku jest 9 owoców.

                **Przykład 2 · przekraczamy 10**

                Oblicz `8 + 5`. Do 8 dokładamy 2 z pięciu, żeby dostać 10. Z pięciu zostały 3. `8 + 2 = 10`, a `10 + 3 = 13`. Wynik to **13**.
                """);
        }

        if (ContainsAny(topic, "odejmowanie"))
        {
            return new(
                """
                ## Odejmowanie to zabieranie albo sprawdzanie różnicy

                Na talerzu leży 9 truskawek. Zjadamy 4. Możemy odsunąć cztery owoce i policzyć te, które zostały. Zostaje 5, więc `9 − 4 = 5`.

                Odejmowanie pomaga też porównać dwie grupy. Jeśli jedna osoba ma 9 naklejek, a druga 6, pytanie „o ile więcej?” oznacza, że liczymy różnicę: `9 − 6`.

                **Sprawdzenie:** do wyniku dodaj to, co zabraliśmy. Jeśli `9 − 4 = 5`, to `5 + 4` powinno znowu dać 9.
                """,
                """
                **Przykład 1 · zostały jabłka**

                Było 12 jabłek. Dzieci zjadły 3. Cofamy się o trzy liczby: 12, 11, 10, 9. Zostało **9 jabłek**.

                **Przykład 2 · ile brakuje?**

                Ala ma 7 naklejek, a Bartek 10. Ile brakuje Ali do wyniku Bartka? Liczymy od 7 do 10: 8, 9, 10 — trzy kroki. `10 − 7 = 3`.
                """);
        }

        if (ContainsAny(topic, "mnożenie", "tabliczk"))
        {
            return new(
                """
                ## Mnożenie to szybkie liczenie równych grup

                Na każdym z 3 talerzy leżą po 4 truskawki. Zamiast liczyć po jednej do 12, dodajemy `4 + 4 + 4`. To właśnie `3 × 4`: **trzy grupy po cztery**, razem 12 truskawek.

                Pierwsza liczba mówi, ile jest grup. Druga mówi, ile elementów ma każda grupa. Kolejność można zamienić i suma pozostanie taka sama: 3 rzędy po 4 to tyle samo co 4 rzędy po 3, choć obrazek będzie wyglądał inaczej.

                **Wskazówka:** narysuj kropki w równych rzędach. Tabliczka mnożenia staje się wtedy obrazkiem, a nie listą, którą trzeba zgadywać z pamięci.
                """,
                """
                **Przykład 1 · koszyki z jabłkami**

                Są 4 koszyki, w każdym po 3 jabłka: `3 + 3 + 3 + 3 = 12`. Krótszy zapis to `4 × 3 = 12`. Uważaj: to **4 koszyki**, po **3 jabłka** w każdym.

                **Przykład 2 · sprytny podział**

                Oblicz `6 × 5`. Możesz policzyć pięć szóstek: `6 + 6 + 6 + 6 + 6 = 30`. Albo pomyśleć o pięciu dziesiątkach podzielonych na pół — też otrzymasz 30.
                """);
        }

        if (ContainsAny(topic, "dzielenie"))
        {
            return new(
                """
                ## Dzielenie pomaga podzielić sprawiedliwie

                Dwanaście winogron dzielimy po równo między 3 dzieci. Każdemu dajemy po jednym, potem znowu po jednym, aż winogrona się skończą. Każde dziecko dostanie 4. Zapisujemy `12 ÷ 3 = 4`.

                W dzieleniu z resztą nie wszystko musi się rozdzielić. Trzeba jednak pamiętać o dwóch rzeczach: nikt nie dostaje mniej niż pozostali, a reszta jest **mniejsza od liczby grup**.

                **Sprawdzenie:** liczba grup razy liczba rzeczy w każdej grupie, plus reszta, musi dać początkową liczbę rzeczy.
                """,
                """
                **Przykład 1 · równe porcje**

                Piętnaście truskawek rozkładamy do 5 miseczek. Każda miseczka dostaje po 3, bo `5 × 3 = 15`. Zatem `15 ÷ 5 = 3`.

                **Przykład 2 · coś zostało**

                Mamy 14 śliwek i 4 dzieci. Każde dostaje po 3 śliwki, czyli rozdajemy 12. Zostają 2. `14 ÷ 4 = 3 r. 2`, bo `4 × 3 + 2 = 14`.
                """);
        }

        if (ContainsAny(topic, "ułamk"))
        {
            return new(
                """
                ## Ułamek nazywa równą część całości

                Wyobraź sobie okrągły placek. Przecinamy go na 2 **równe** części i jedną dajemy gościowi: to `1/2`. Gdy podzielimy placek na 4 równe kawałki i damy jeden, jest to `1/4`.

                Dolna liczba mówi, na ile równych części podzieliliśmy całość. Górna mówi, ile tych części bierzemy. Części muszą być jednakowe — nie można nazwać „połową” dwóch różnych kawałków.

                **Zapamiętaj:** im więcej równych kawałków tej samej całości, tym mniejszy jest jeden kawałek.
                """,
                """
                **Przykład 1 · pizza**

                Pizzę dzielimy na 4 równe kawałki. Zjedliśmy 3. Zjedzona część to `3/4`, a na stole została `1/4`.

                **Przykład 2 · te same ilości**

                Jedna połowa pizzy to tyle samo co dwie ćwiartki. Każdą ćwiartkę można jeszcze przeciąć na pół: `1/2 = 2/4`.
                """);
        }

        if (ContainsAny(topic, "pieniądz", "zakup", "sklep"))
        {
            return new(
                """
                ## Pieniądze liczymy tak jak inne liczby

                W sklepie płacimy za rzeczy, a każda cena ma swoją wartość. Jeśli sok kosztuje 4 zł, a jabłko 2 zł, razem płacimy `4 + 2 = 6 zł`. Jednostki „złote” nie gubimy — wynik też opisuje pieniądze.

                Gdy płacisz większą kwotą, reszta to różnica między tym, co wręczasz, a ceną. Najpierw sprawdź, czy masz dość pieniędzy, a dopiero potem odejmij cenę.

                **Dobry nawyk:** na końcu dopisz złote albo grosze. Sam wynik „3” nie mówi jeszcze, czy chodzi o 3 zł, 3 jabłka czy 3 minuty.
                """,
                """
                **Przykład 1 · ile kosztują owoce?**

                Gruszka kosztuje 3 zł, a banan 4 zł. `3 zł + 4 zł = 7 zł`. Dwie gruszki kosztują `2 × 3 zł = 6 zł`.

                **Przykład 2 · obliczamy resztę**

                Masz banknot 10 zł i kupujesz sok za 6 zł. Odkładamy 6 zł z dziesiątki: `10 − 6 = 4`. Reszta wynosi **4 zł**. Sprawdź: `6 zł + 4 zł = 10 zł`.
                """);
        }

        if (ContainsAny(topic, "czas i mas", "jednostki czasu i masy"))
        {
            return new(
                """
                ## Każda wielkość ma własną jednostkę

                Czas podajemy w godzinach i minutach, a masę w kilogramach i gramach. Nie dodajemy bezpośrednio godzin do kilogramów — najpierw sprawdzamy, jakiej wielkości dotyczy pytanie. Jedna godzina to 60 minut, a jeden kilogram to 1000 gramów.

                Przy zamianie większej jednostki na mniejszą mnożymy. Przy zamianie mniejszej na większą dzielimy. Przed obliczeniem zapisz jednostkę przy każdej liczbie.
                """,
                """
                **Przykład 1 · zamiana masy**

                Dwa kilogramy to dwa razy po 1000 gramów: `2 × 1000 = 2000 g`.

                **Przykład 2 · czas trwania**

                Zajęcia zaczęły się o 9:20 i skończyły o 10:00. Od 9:20 do 10:00 mija 40 minut.
                """);
        }

        if (ContainsAny(topic, "czas", "zegar", "kalendarz"))
        {
            return new(
                """
                ## Czas pomaga zaplanować dzień

                Rano jesz śniadanie, potem idziesz do szkoły, a po lekcjach wracasz do domu. Układamy wydarzenia w kolejności i sprawdzamy, co było wcześniej, a co później.

                Zegar z dużą wskazówką pokazuje minuty, a krótka wskazówka wskazuje godzinę. Gdy długa stoi na 12, odczytujemy pełną godzinę: krótka na 7 oznacza **7:00**.

                Jedna godzina to 60 minut. Kiedy porównujemy czas, możemy liczyć od początku do końca albo zamienić wszystko na minuty.
                """,
                """
                **Przykład 1 · plan dnia**

                Trening zaczyna się o 4:00 i trwa godzinę. Godzinę później jest 5:00, więc trening kończy się o **5:00**.

                **Przykład 2 · pół godziny**

                Film zaczął się o 3:00 i trwał pół godziny. Połówka z 60 minut to 30 minut. Film kończy się o **3:30**.
                """);
        }

        if (ContainsAny(topic, "miar", "mierzen", "długość", "masa", "pojemność", "jednostk"))
        {
            return new(
                """
                ## Mierzymy, żeby uczciwie porównać

                Kiedy porównujesz dwa patyki, połóż je obok siebie tak, by zaczynały się w tym samym miejscu. Dopiero wtedy widać, który jest dłuższy. Linijkę przykładamy początkiem skali do początku przedmiotu.

                Centymetry mierzą krótkie rzeczy, a metry — dłuższe. Kilogramy opisują masę, litry — pojemność. Zanim policzysz, sprawdź, czy porównujesz tę samą jednostkę.

                **Szacowanie:** zanim użyjesz linijki, spróbuj przewidzieć wynik. Potem zmierz i zobacz, czy twoje przypuszczenie było blisko.
                """,
                """
                **Przykład 1 · dwa ołówki**

                Jeden ołówek ma 14 cm, drugi 9 cm. Różnicę obliczamy: `14 − 9 = 5`. Pierwszy ołówek jest dłuższy o **5 cm**.

                **Przykład 2 · zamiana metra**

                Jeden metr ma 100 centymetrów. Dwa metry to dwie setki: `2 × 100 = 200 cm`. Czyli `2 m = 200 cm`.
                """);
        }

        if (ContainsAny(topic, "figur", "kształt", "geometri", "symetri", "obwód", "pole"))
        {
            return new(
                """
                ## Figury można znaleźć wszędzie

                Zegar przypomina koło, okno może być prostokątem, a kanapka przecięta po skosie tworzy trójkąt. Figury rozpoznajemy po ich cechach — nie po kolorze ani wielkości.

                Trójkąt ma 3 boki i 3 wierzchołki. Kwadrat i prostokąt mają po 4 boki. Wierzchołek to miejsce, w którym spotykają się boki.

                **Symetria** oznacza, że po złożeniu wzdłuż pewnej linii obie strony pasują do siebie. Możesz to sprawdzić na papierowej figurze, zginając ją na pół.
                """,
                """
                **Przykład 1 · wybierz kształt**

                Chcesz narysować dach domku. Trójkąt ma spiczasty wierzchołek u góry, więc pasuje na dach. Ściany domu mogą być prostokątem.

                **Przykład 2 · obwód z klocków**

                Kwadrat ma boki długości 3 cm. Idziemy dookoła i dodajemy wszystkie boki: `3 + 3 + 3 + 3 = 12 cm`. Obwód kwadratu wynosi **12 cm**.
                """);
        }

        if (ContainsAny(topic, "tabel", "dane", "wykres", "piktogram", "logik", "wzor", "rytm", "sekwenc"))
        {
            return new(
                """
                ## Dane opowiadają krótką historię

                Klasa głosuje na ulubiony owoc. Każdy głos to jeden znaczek w tabeli. Zliczamy znaczki, porównujemy grupy i sprawdzamy, czego uczniowie wybrali najwięcej.

                Wzór to powtarzająca się zasada. Jeśli układamy czerwony klocek, niebieski klocek, czerwony, niebieski, możemy przewidzieć kolejny kolor.

                **Nie zgaduj od razu:** spójrz na kilka elementów i zapytaj: „Co zmienia się za każdym razem? Co się powtarza?”.
                """,
                """
                **Przykład 1 · głosy na owoce**

                Jabłka dostały 5 głosów, a gruszki 3. Razem oddano `5 + 3 = 8` głosów. Jabłka wybrały 2 osoby więcej, bo `5 − 3 = 2`.

                **Przykład 2 · jaki element będzie następny?**

                Kółko, trójkąt, kółko, trójkąt… powtarzają się dwa kształty. Po czwartym elemencie zaczyna się od nowa, więc kolejny będzie **kółkiem**.
                """);
        }

        var examples = grade switch
        {
            1 => "Dzieci liczą 6 klocków i dokładają jeszcze 2. Liczymy dalej: 7, 8. Razem jest 8 klocków.",
            2 => "W pudełku są 24 kredki. Dzieci rozkładają je po równo do 4 kubków: 24 ÷ 4 = 6 kredek w każdym.",
            _ => "Na trzech półkach stoi po 125 książek. Razem jest 125 + 125 + 125 = 375 książek.",
        };

        return new(
            """
            ## Jak się tego nauczyć?

            Zacznij od prawdziwych przedmiotów: owoców, klocków, kart albo narysowanych kropek. Ułóż zadanie tak, aby można je było zobaczyć. Potem opowiedz własnymi słowami, co się dzieje.

            Gdy rozumiesz już sytuację, zapisz ją działaniem. Na końcu przeczytaj pytanie jeszcze raz i odpowiedz pełnym zdaniem z właściwą jednostką.
            """,
            $"**Przykład z lekcji · opowiedz, co się dzieje:** {example}\n\n**Przykład 2 · pokaż zadanie:** {examples}\n\nPowiedz, co oznacza każda liczba w działaniu. Jeżeli nie umiesz tego wyjaśnić, narysuj sytuację i policz elementy jeszcze raz.");
    }

    private static MathLessonTeachingContent ForUpperPrimary(int grade, string topic, string example)
    {
        if (ContainsAny(topic, "średnia"))
        {
            return new(string.Empty, string.Empty);
        }

        if (ContainsAny(topic, "dodawanie", "odejmowanie"))
        {
            return new(
                """
                ## Najpierw rozpoznaj, co dzieje się z wielkością

                Dodawanie łączy wartości, odejmowanie znajduje różnicę albo brakującą część. W obliczeniach pisemnych ustaw cyfry według ich miejsca: jedności pod jednościami, dziesiątki pod dziesiątkami. Przeniesienie lub pożyczkę zapisuj od razu, żeby nie zgubić jej w następnym kroku.

                Sprawdzaj działaniem odwrotnym: sumę można sprawdzić odejmowaniem, a różnicę dodawaniem. W zadaniu tekstowym kontroluj też, czy odpowiedź opisuje to, o co pytano.
                """,
                """
                **Przykład 1 · przeniesienie**

                `358 + 276`: jedności `8 + 6 = 14`, zapisujemy 4 i przenosimy 1 dziesiątkę. Dziesiątki `5 + 7 + 1 = 13`, zapisujemy 3 i przenosimy 1 setkę. Setki `3 + 2 + 1 = 6`. Wynik: **634**.

                **Przykład 2 · sprawdzenie odejmowania**

                Jeśli obliczysz `700 − 268 = 432`, sprawdź: `432 + 268 = 700`. Zgadza się, więc różnica jest poprawna.
                """);
        }

        if (ContainsAny(topic, "mnożenie pisemne"))
        {
            return new(
                """
                ## Mnożenie pisemne rozkłada liczbę na miejsca

                Przy mnożeniu przez liczbę wielocyfrową mnożymy osobno przez jedności, dziesiątki, setki i tak dalej. Każdy kolejny iloczyn częściowy przesuwamy o jedno miejsce w lewo, bo mnożymy przez większą jednostkę.

                Zanim dodasz iloczyny częściowe, sprawdź ich położenie w kolumnach. Pomyłka o jedno miejsce może zmienić wynik dziesięciokrotnie.
                """,
                """
                **Przykład · 234 × 12**

                1. Mnożymy przez 2 jedności: `234 × 2 = 468`.
                2. Mnożymy przez 1 dziesiątkę: `234 × 10 = 2340`.
                3. Dodajemy iloczyny: `468 + 2340 = 2808`.
                4. Wynik to **2808**.
                """);
        }

        if (ContainsAny(topic, "dzielenie pisemne"))
        {
            return new(
                """
                ## Dzielenie pisemne powtarza ten sam cykl

                Przy każdej cyfrze dzielnej pytamy: ile razy dzielnik mieści się w dotychczas rozpatrywanej liczbie? Zapisujemy tę cyfrę ilorazu, mnożymy, odejmujemy i sprowadzamy kolejną cyfrę. Reszta po każdym kroku musi być mniejsza od dzielnika.

                Na końcu sprawdź wynik: dzielnik razy iloraz, plus reszta, ma dać dzielną.
                """,
                """
                **Przykład · 375 ÷ 5**

                1. `37 ÷ 5 = 7` reszty 2, bo `7 × 5 = 35`.
                2. Sprowadzamy 5: mamy 25. `25 ÷ 5 = 5`.
                3. Iloraz to **75**. Sprawdzenie: `75 × 5 = 375`.
                """);
        }

        if (ContainsAny(topic, "kolejność działań", "wyrażen"))
        {
            return new(
                """
                ## Kolejność działań usuwa niejednoznaczność

                Najpierw obliczamy nawiasy, potem potęgi, mnożenie i dzielenie od lewej do prawej, a na końcu dodawanie i odejmowanie również od lewej do prawej. Działania na tym samym poziomie wykonujemy po kolei.

                Nawias jest sposobem na wyraźne wskazanie, co ma zostać policzone razem. Zanim zaczniesz, oznacz w wyrażeniu działania, które wykonasz w pierwszej kolejności.
                """,
                """
                **Przykład · porównaj dwa zapisy**

                `7 + 5 × 2`: najpierw mnożenie `5 × 2 = 10`, potem `7 + 10 = 17`.

                `(7 + 5) × 2`: najpierw nawias `7 + 5 = 12`, potem `12 × 2 = 24`.
                """);
        }

        if (ContainsAny(topic, "proporc", "skala", "stosunek", "prędkość", "droga i czas"))
        {
            return new(
                """
                ## Zależności pomagają znaleźć brakującą wartość

                W proporcji porównujemy dwie równe relacje. W skali każda odległość na rysunku odpowiada określonej odległości w rzeczywistości. Przy zadaniach o drodze pamiętamy, że droga to prędkość pomnożona przez czas.

                Zanim obliczysz, sprawdź jednostki i zdecyduj, czy wielkości rosną razem. Jeśli więcej produktów kosztuje więcej, zależność jest wprost proporcjonalna.
                """,
                """
                **Przykład · ta sama cena za sztukę**

                3 zeszyty kosztują 12 zł. Jeden kosztuje `12 ÷ 3 = 4 zł`. 5 takich zeszytów kosztuje `5 × 4 = 20 zł`.

                **Przykład · droga**

                Rower jedzie 12 km/h przez 2 godziny. `droga = 12 × 2 = 24 km`.
                """);
        }

        if (ContainsAny(topic, "procent"))
        {
            return new(
                """
                ## Dlaczego procent można obliczać na kilka sposobów?

                Procent znaczy „na sto”. `25%` to `25/100`, czyli jedna czwarta całości. Dlatego 25% z 80 można obliczyć jako `80 ÷ 4`. Możesz też zamienić procent na liczbę dziesiętną: `25% = 0,25`, a następnie pomnożyć przez 80.

                Przy rabacie pilnuj, o co pyta zadanie: obliczenie rabatu daje kwotę obniżki, a nie nową cenę. Nowa cena to cena początkowa **minus** obniżka.
                """,
                """
                **Przykład · rabat w dwóch krokach**

                Plecak kosztuje 120 zł, a rabat wynosi 15%.
                1. `10%` ze 120 zł to 12 zł; `5%` to połowa tej kwoty, czyli 6 zł.
                2. Rabat to `12 + 6 = 18 zł`.
                3. Cena po rabacie: `120 − 18 = 102 zł`.
                """);
        }

        if (ContainsAny(topic, "ułamk"))
        {
            return new(
                """
                ## Ułamek to dzielenie zapisane krócej

                Kreska ułamkowa oznacza dzielenie licznika przez mianownik. Przy dodawaniu ułamków trzeba najpierw porównywać jednakowe części. Dlatego sprowadzamy je do wspólnego mianownika — mówimy w ten sposób o takich samych rozmiarach kawałków.

                Mnożąc ułamki, mnożymy liczniki przez liczniki i mianowniki przez mianowniki. Przy dzieleniu przez ułamek pytamy, ile takich kawałków mieści się w liczbie, którą dzielimy.
                """,
                """
                **Przykład 1 · wspólny mianownik**

                `1/2 + 1/3`. Połowa to `3/6`, a jedna trzecia to `2/6`. Teraz dodajemy równe części: `3/6 + 2/6 = 5/6`.

                **Przykład 2 · dzielenie**

                `3/4 ÷ 1/2` oznacza: ile połówek mieści się w trzech czwartych? To półtorej połówki, więc wynik to `3/2 = 1 1/2`.
                """);
        }

        if (ContainsAny(topic, "równan", "niewiadom"))
        {
            return new(
                """
                ## Równanie jest wagą, która musi pozostać w równowadze

                Znak równości mówi, że lewa i prawa strona mają tę samą wartość. Niewiadoma to liczba, której jeszcze nie znamy. Możemy wykonywać działania po obu stronach równania, pod warunkiem że robimy to samo — wtedy równowaga pozostaje.

                Celem jest zostawić niewiadomą samą. Odwracamy działania w odwrotnej kolejności: po dodawaniu odejmujemy, po mnożeniu dzielimy. Na koniec podstawiamy wynik do pierwotnego równania.
                """,
                """
                **Przykład · równanie krok po kroku**

                Rozwiąż `3x + 5 = 20`.
                1. Odejmij 5 po obu stronach: `3x = 15`.
                2. Podziel obie strony przez 3: `x = 5`.
                3. Sprawdź: `3 × 5 + 5 = 20`. Zgadza się.
                """);
        }

        if (ContainsAny(topic, "potęg", "pierwiast"))
        {
            return new(
                """
                ## Potęgowanie skraca powtarzające się mnożenie

                `3⁴` oznacza cztery czynniki równe 3: `3 × 3 × 3 × 3`. Mała liczba u góry to wykładnik — mówi, ile razy mnożymy podstawę przez samą siebie. Nie oznacza mnożenia podstawy przez wykładnik.

                Pierwiastek kwadratowy działa w drugą stronę: pyta, jaka liczba pomnożona przez siebie daje liczbę pod pierwiastkiem.
                """,
                """
                **Przykład 1 · potęga**

                `2⁴ = 2 × 2 × 2 × 2`. Najpierw `2 × 2 = 4`, potem `4 × 2 = 8`, a na końcu `8 × 2 = 16`.

                **Przykład 2 · pierwiastek**

                `√81 = 9`, bo `9 × 9 = 81`. Sprawdzając pierwiastek, zawsze podnieś otrzymaną liczbę do kwadratu.
                """);
        }

        if (ContainsAny(topic, "dane", "statyst", "prawdopodob"))
        {
            return new(
                """
                ## Zanim policzysz, sprawdź, co opisują dane

                Dane można opisać na różne sposoby. Średnia dzieli sumę po równo, mediana wskazuje środek uporządkowanego szeregu, a dominanta jest wartością pojawiającą się najczęściej. Każda odpowiada na inne pytanie.

                Prawdopodobieństwo porównuje liczbę wyników sprzyjających z liczbą wszystkich możliwych wyników — zakładamy, że każdy wynik jest jednakowo możliwy.
                """,
                """
                **Przykład · kostka**

                Przy rzucie zwykłą kostką są 6 możliwych wyników. Wynikom większym niż 4 odpowiadają 5 i 6 — dwa wyniki. Prawdopodobieństwo to `2/6 = 1/3`.
                """);
        }

        if (ContainsAny(topic, "pole", "obwód", "geometri", "trójkąt", "kąt", "brył", "pitagoras"))
        {
            return new(
                """
                ## Geometria zaczyna się od rysunku

                Zanim wstawisz liczby do wzoru, zaznacz na szkicu wszystkie długości i zapisz, czego szukasz. Pole opisuje powierzchnię przykrywaną przez figurę, a obwód — długość drogi dookoła niej. Używają różnych jednostek: `cm²` dla pola i `cm` dla obwodu.

                Wysokość musi być prostopadła do podstawy. Nie zawsze jest tym samym co bok figury — szczególnie w równoległoboku i trapezie.
                """,
                """
                **Przykład · pole trójkąta**

                Podstawa ma 10 cm, a wysokość 6 cm.
                1. Prostokąt o tych wymiarach miałby pole `10 × 6 = 60 cm²`.
                2. Trójkąt zajmuje połowę takiego prostokąta.
                3. `60 ÷ 2 = 30 cm²`.
                """);
        }

        var level = grade switch
        {
            4 => "Zapisz, co wiesz, czego szukasz i w jakich jednostkach podano dane. Wybierz działanie, wykonaj je i sprawdź wynik na prostszym przykładzie.",
            5 => "Najpierw zdecyduj, jaką regułę lub wzór zastosować. Rozpisz każdy krok i sprawdź, czy wynik ma odpowiednią jednostkę oraz rozsądny rozmiar.",
            6 => "Przetłumacz treść na działanie, wzór albo rysunek. Oblicz spokojnie, zapisując jednostki, a potem odwróć rozumowanie, by sprawdzić wynik.",
            7 => "Zapisz znane informacje i niewiadomą. Wybierz własność, która łączy te dane, uzasadnij każdy krok i podstaw wynik do warunków zadania.",
            _ => "Zacznij od uporządkowania danych i wybrania strategii. Uzasadnij zastosowany wzór, rozpisz obliczenia oraz sprawdź rozwiązanie w treści zadania.",
        };

        return new(
            $"""
            ## Jak dojść do rozwiązania?

            {level}

            **Kontrola po obliczeniach:** sprawdź kolejność działań, znaki, jednostki i to, czy odpowiedź rzeczywiście odpowiada na pytanie. Nie pomijaj kroków między wzorem a wynikiem — właśnie tam najłatwiej znaleźć pomyłkę.
            """,
            $"""
            **Rozłóż przykład z lekcji na kroki**

            {example}

            1. Nazwij wielkość, której szukasz, i wypisz dane.
            2. Zapisz działanie lub regułę, która łączy te dane.
            3. Wykonaj obliczenia, nie pomijając kroków pośrednich.
            4. Sprawdź wynik i dopisz jednostkę, jeśli jest potrzebna.
            """);
    }

    private static bool ContainsAny(string text, params string[] fragments) =>
        fragments.Any(fragment => text.Contains(fragment, StringComparison.Ordinal));
}
