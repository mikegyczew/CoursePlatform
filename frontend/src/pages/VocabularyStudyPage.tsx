import { useEffect, useState } from "react";
import type { VocabularyItem } from "../types/vocabulary";
import { getStudyVocabularyItems, reviewVocabularyItem } from "../services/vocabularyService";
import { getAuthToken } from "../services/authService";

interface VocabularyStudyPageProps {
  onBack: () => void;
}

export function VocabularyStudyPage({ onBack }: VocabularyStudyPageProps) {
  const [cards, setCards] = useState<VocabularyItem[]>([]);
  const [totalCards, setTotalCards] = useState(0);
  const [easyCount, setEasyCount] = useState(0);
  const [revealed, setRevealed] = useState(false);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [level, setLevel] = useState<"A1" | "A2" | "B1" | "B2">("A1");

  useEffect(() => {
    let cancelled = false;
    void getStudyVocabularyItems(level)
      .then((loadedCards) => {
        if (cancelled) return;
        setCards(loadedCards);
        setTotalCards(loadedCards.length);
      })
      .catch((err: unknown) => {
        if (!cancelled) setError(err instanceof Error ? err.message : "Nie udało się pobrać fiszek.");
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });
    return () => { cancelled = true; };
  }, [level]);

  async function speakKorean(text: string) {
    setError(null);

    try {
      const token = getAuthToken();
      if (!token) {
        throw new Error("Brak tokena JWT.");
      }

      const apiBase = (import.meta.env.VITE_API_URL ?? "").trim();
      const apiUrl = apiBase
        ? `${apiBase.replace(/\/$/, "")}/api`
        : "/api";
      const response = await fetch(`${apiUrl}/vocabulary/speech`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${token}`,
        },
        body: JSON.stringify({ text }),
      });

      if (!response.ok) {
        throw new Error("Serwerowy odczyt głosowy jest chwilowo niedostępny.");
      }

      const audio = new Audio(URL.createObjectURL(await response.blob()));
      await audio.play();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Nie udało się odtworzyć wymowy.");
    }
  }

  function handleLevelChange(nextLevel: "A1" | "A2" | "B1" | "B2") {
    setLevel(nextLevel);
    setLoading(true);
    setRevealed(false);
    setCards([]);
    setTotalCards(0);
    setEasyCount(0);
    setError(null);
  }

  function handleRating(rating: number) {
    const card = cards[0];
    if (!card) return;
    const remaining = cards.slice(1);
    setCards(rating === 3 ? remaining : [...remaining, card]);
    if (rating === 3) setEasyCount((count) => count + 1);
    setRevealed(false);
    setError(null);

    void reviewVocabularyItem(card.id, rating).catch((err: unknown) => {
      setCards((current) => [card, ...current]);
      if (rating === 3) setEasyCount((count) => Math.max(0, count - 1));
      setError(err instanceof Error ? err.message : "Nie udało się zapisać odpowiedzi. Słówko wróciło do powtórki.");
    });
  }

  if (loading) return <main className="container vocabulary-page"><p className="status">Ładowanie fiszek...</p></main>;
  const card = cards[0];

  return (
    <main className="container vocabulary-page">
      <button className="back-button" type="button" onClick={onBack}>← Powrót do słownictwa</button>
      <section className="vocabulary-heading">
        <div><p className="vocabulary-kicker">Powtórka</p><h2>Koreański → Angielski</h2></div>
        <div className="vocabulary-study-controls">
          <label>
            Poziom
            <select value={level} onChange={(event) => handleLevelChange(event.target.value as typeof level)}>
              <option value="A1">A1</option>
              <option value="A2">A2</option>
              <option value="B1">B1</option>
              <option value="B2">B2</option>
            </select>
          </label>
          {totalCards > 0 && <span>Easy: {easyCount} / {totalCards}</span>}
        </div>
      </section>
      {error && <p className="status error">{error}</p>}
      {!card ? (
        <section className="vocabulary-panel vocabulary-study-complete">
          <h3>{totalCards === 0 ? "Brak słówek na tym poziomie" : "Wszystkie słówka oznaczone jako Easy"}</h3>
          <p>{totalCards === 0
            ? "Wybierz inny poziom albo dodaj słówka w bibliotece."
            : `Gotowe: ${easyCount} / ${totalCards}. Każde słówko z tego poziomu zostało ocenione jako Easy.`}</p>
          <button type="button" onClick={onBack}>Wróć do słownictwa</button>
        </section>
      ) : (
        <section className="vocabulary-panel vocabulary-study-card">
          <p className="vocabulary-study-direction">Co oznacza?</p>
          <div className="vocabulary-study-word-row">
            <strong className="vocabulary-study-word">{card.word}</strong>
            <button
              type="button"
              className="vocabulary-speak-button"
              onClick={() => void speakKorean(card.word)}
              aria-label="Wypowiedz słowo po koreańsku"
              title="Wypowiedz po koreańsku"
            >
              🔊 Odsłuchaj
            </button>
          </div>
          {revealed && (
            <div className="vocabulary-study-answer">
              <strong>{card.translation}</strong>
              {card.romanization && <span>{card.romanization}</span>}
              {card.exampleSentence && <p>{card.exampleSentence}</p>}
              {card.exampleTranslation && <p>{card.exampleTranslation}</p>}
            </div>
          )}
          {!revealed ? (
            <button
              type="button"
              className="vocabulary-show-answer-button"
              onClick={() => setRevealed(true)}
            >
              Pokaż odpowiedź
            </button>
          ) : (
            <div className="vocabulary-rating-actions">
              <button type="button" onClick={() => handleRating(0)}>Again</button>
              <button type="button" onClick={() => handleRating(1)}>Hard</button>
              <button type="button" onClick={() => handleRating(2)}>Good</button>
              <button type="button" onClick={() => handleRating(3)}>Easy</button>
            </div>
          )}
        </section>
      )}
    </main>
  );
}
