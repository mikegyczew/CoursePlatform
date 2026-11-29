import { useEffect, useState } from "react";
import type { VocabularyItem } from "../types/vocabulary";
import { getDueVocabularyItems, reviewVocabularyItem } from "../services/vocabularyService";
import { getAuthToken } from "../services/authService";

interface VocabularyStudyPageProps {
  onBack: () => void;
}

export function VocabularyStudyPage({ onBack }: VocabularyStudyPageProps) {
  const [cards, setCards] = useState<VocabularyItem[]>([]);
  const [index, setIndex] = useState(0);
  const [revealed, setRevealed] = useState(false);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [level, setLevel] = useState<"A1" | "A2" | "B1" | "B2">("A1");

  useEffect(() => {
    void getDueVocabularyItems(level)
      .then(setCards)
      .catch((err: unknown) => setError(err instanceof Error ? err.message : "Nie udało się pobrać fiszek."))
      .finally(() => setLoading(false));
  }, [level]);

  async function speakKorean(text: string) {
    setError(null);

    if ("speechSynthesis" in window) {
      const voices = window.speechSynthesis.getVoices();
      const koreanVoice = voices.find((voice) =>
        voice.lang.toLowerCase().replace("_", "-").startsWith("ko")
      );

      if (koreanVoice) {
        window.speechSynthesis.cancel();
        const utterance = new SpeechSynthesisUtterance(text);
        utterance.voice = koreanVoice;
        utterance.lang = "ko-KR";
        utterance.rate = 0.82;
        window.speechSynthesis.speak(utterance);
        return;
      }
    }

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

  useEffect(() => {
    return () => {
      if ("speechSynthesis" in window) {
        window.speechSynthesis.cancel();
      }
    };
  }, [index]);

  function handleLevelChange(nextLevel: "A1" | "A2" | "B1" | "B2") {
    setLevel(nextLevel);
    setLoading(true);
    setIndex(0);
    setRevealed(false);
  }

  async function handleRating(rating: number) {
    const card = cards[index];
    if (!card) return;
    try {
      await reviewVocabularyItem(card.id, rating);
      setIndex((current) => current + 1);
      setRevealed(false);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Nie udało się zapisać odpowiedzi.");
    }
  }

  if (loading) return <main className="container vocabulary-page"><p className="status">Ładowanie fiszek...</p></main>;
  const card = cards[index];

  return (
    <main className="container vocabulary-page">
      <button className="back-button" type="button" onClick={onBack}>← Powrót do słownictwa</button>
      <section className="vocabulary-heading">
        <div><p className="vocabulary-kicker">Powtórka</p><h2>Koreański → Polski</h2></div>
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
          {cards.length > 0 && <span>{Math.min(index + 1, cards.length)} / {cards.length}</span>}
        </div>
      </section>
      {error && <p className="status error">{error}</p>}
      {!card ? (
        <section className="vocabulary-panel vocabulary-study-complete">
          <h3>To wszystko na dziś</h3>
          <p>Nie ma więcej słówek do powtórki.</p>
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
              <button type="button" onClick={() => void handleRating(0)}>Again</button>
              <button type="button" onClick={() => void handleRating(1)}>Hard</button>
              <button type="button" onClick={() => void handleRating(2)}>Good</button>
              <button type="button" onClick={() => void handleRating(3)}>Easy</button>
            </div>
          )}
        </section>
      )}
    </main>
  );
}
