import { useEffect, useMemo, useState, type FormEvent } from "react";
import type { CreateVocabularyItem, VocabularyItem } from "../types/vocabulary";
import { getAuthToken } from "../services/authService";
import {
  createVocabularyCategory,
  createVocabularyItem,
  createVocabularyItems,
  deleteVocabularyItem,
  getVocabularyCategories,
  getVocabularyItems,
  updateVocabularyItem,
  bulkAssignCategories,
  copyVocabularyCategory,
  resetVocabularyReview,
  resetAllVocabularyReviews,
} from "../services/vocabularyService";

interface VocabularyPageProps {
  onBack: () => void;
  onStudy: () => void;
}

export function VocabularyPage({ onBack, onStudy }: VocabularyPageProps) {
  const [items, setItems] = useState<VocabularyItem[]>([]);
  const [categories, setCategories] = useState<{ id: number; name: string; description: string | null }[]>([]);
  const [loading, setLoading] = useState(true);
  const [currentTime] = useState(() => Date.now());
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);
  const [search, setSearch] = useState("");
  const [categoryFilter, setCategoryFilter] = useState<number | "all">("all");
  const [statusFilter, setStatusFilter] = useState<"all" | "new" | "due" | "mastered">("all");
  const [sort, setSort] = useState<"newest" | "mastery">("newest");
  const [levelFilter, setLevelFilter] = useState<"all" | "A1" | "A2" | "B1" | "B2">("all");
  const [selected, setSelected] = useState<number[]>([]);
  const [bulkCategory, setBulkCategory] = useState<number | "">("");
  const [bulkText, setBulkText] = useState("");
  const [showBulk, setShowBulk] = useState(false);
  const [page, setPage] = useState(1);
  const [editing, setEditing] = useState<VocabularyItem | null>(null);
  const [form, setForm] = useState<CreateVocabularyItem>({ word: "", translation: "", source: "Duolingo" });

  async function load() {
    setLoading(true);
    setError(null);
    try {
      const [loadedItems, loadedCategories] = await Promise.all([
        getVocabularyItems(),
        getVocabularyCategories(),
      ]);
      setItems(loadedItems);
      setCategories(loadedCategories);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Nie udało się pobrać słownictwa.");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    let cancelled = false;
    void Promise.all([getVocabularyItems(), getVocabularyCategories()])
      .then(([loadedItems, loadedCategories]) => {
        if (cancelled) return;
        setItems(loadedItems);
        setCategories(loadedCategories);
        setLoading(false);
      })
      .catch((err: unknown) => {
        if (cancelled) return;
        setError(err instanceof Error ? err.message : "Nie udało się pobrać słownictwa.");
        setLoading(false);
      });
    return () => { cancelled = true; };
  }, []);

  const filtered = useMemo(() => {
    const query = search.trim().toLowerCase();
    const now = currentTime;
    const filteredItems = items.filter((item) => {
      const matchesSearch = !query || item.word.toLowerCase().includes(query) || item.translation.toLowerCase().includes(query);
      const matchesCategory = categoryFilter === "all" || item.categories.some((category) => category.id === categoryFilter);
      const matchesLevel = levelFilter === "all" || item.cefrLevel === levelFilter;
      const matchesStatus = statusFilter === "all"
        || (statusFilter === "new" && item.progress.repetitionCount === 0)
        || (statusFilter === "due" && Date.parse(item.progress.nextReviewAt) <= now)
        || (statusFilter === "mastered" && item.progress.masteryLevel >= 4);
      return matchesSearch && matchesCategory && matchesStatus && matchesLevel;
    });

    return [...filteredItems].sort((left, right) => sort === "mastery"
      ? right.progress.masteryLevel - left.progress.masteryLevel
      : Date.parse(right.createdAt) - Date.parse(left.createdAt));
  }, [items, search, categoryFilter, statusFilter, levelFilter, sort, currentTime]);

  const pageSize = 100;
  const pageCount = Math.max(1, Math.ceil(filtered.length / pageSize));
  const safePage = Math.min(page, pageCount);
  const pagedItems = filtered.slice((safePage - 1) * pageSize, safePage * pageSize);

  async function speakKorean(text: string) {
    setError(null);

    try {
      const token = getAuthToken();
      if (!token) throw new Error("Brak tokena JWT.");
      const apiBase = (import.meta.env.VITE_API_URL ?? "").trim();
      const apiUrl = apiBase ? `${apiBase.replace(/\/$/, "")}/api` : "/api";
      const response = await fetch(`${apiUrl}/vocabulary/speech`, {
        method: "POST",
        headers: { "Content-Type": "application/json", Authorization: `Bearer ${token}` },
        body: JSON.stringify({ text }),
      });
      if (!response.ok) throw new Error("Nie udało się odtworzyć wymowy.");
      const audio = new Audio(URL.createObjectURL(await response.blob()));
      await audio.play();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Nie udało się odtworzyć wymowy.");
    }
  }

  async function handleResetItem(itemId: number) {
    if (!window.confirm("Usunąć historię powtórek tego słówka?")) return;
    await resetVocabularyReview(itemId);
    setSuccess("Historia powtórek słówka została usunięta.");
    await load();
  }

  async function handleResetAll() {
    if (!window.confirm("Usunąć wszystkie powtórki z profilu?")) return;
    await resetAllVocabularyReviews();
    setSuccess("Wszystkie powtórki zostały zresetowane.");
    await load();
  }

  async function handleCopyCategory(sourceCategoryId: number) {
    const targetName = window.prompt("Nazwa lub ID kategorii osobistej", "Moje słownictwo");
    if (!targetName) return;
    let target = categories.find((category) => category.name.toLowerCase() === targetName.toLowerCase());
    if (!target) {
      target = await createVocabularyCategory(targetName);
      await load();
    }
    const result = await copyVocabularyCategory(sourceCategoryId, target.id);
    setSuccess(`Dodano do osobistego słownictwa: ${result.copied}.`);
    await load();
  }

  function resetForm() {
    setForm({ word: "", translation: "", source: "Duolingo" });
    setEditing(null);
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setError(null);
    setSuccess(null);
    try {
      if (editing) {
        await updateVocabularyItem(editing.id, form);
      } else {
        await createVocabularyItem(form);
      }
      await load();
      resetForm();
      setSuccess(editing ? "Zapisano zmiany." : "Dodano słówko i możesz od razu dodać kolejne.");
    } catch (err) {
      setError(err instanceof Error ? err.message : "Nie udało się zapisać słówka.");
    }
  }

  async function handleBulkSubmit(event: FormEvent) {
    event.preventDefault();
    setError(null);
    const parsed = bulkText.split(/\n/).map((line) => line.trim()).filter(Boolean).map((line) => {
      const separator = line.includes(" - ") ? " - " : line.includes(" – ") ? " – " : "|";
      const [word, ...rest] = separator === "|" ? line.split("|") : line.split(separator);
      return { word: (word ?? "").trim(), translation: rest.join(separator).trim(), source: "Duolingo" };
    }).filter((item) => item.word);
    if (parsed.length === 0) {
      setError("Nie znaleziono żadnych prawidłowych wpisów.");
      return;
    }
    try {
      await createVocabularyItems(parsed);
      setBulkText("");
      setShowBulk(false);
      setSuccess(`Dodano fiszki: ${parsed.length}.`);
      await load();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Nie udało się dodać wielu słówek.");
    }
  }

  async function handleCreateCategory() {
    const name = window.prompt("Nazwa nowej kategorii");
    if (!name) return;
    try {
      await createVocabularyCategory(name);
      await load();
      setSuccess("Dodano kategorię.");
    } catch (err) {
      setError(err instanceof Error ? err.message : "Nie udało się utworzyć kategorii.");
    }
  }

  async function handleBulkCategory() {
    if (!bulkCategory || selected.length === 0) return;
    await bulkAssignCategories(selected, [Number(bulkCategory)]);
    setSelected([]);
    await load();
  }

  function startEdit(item: VocabularyItem) {
    setEditing(item);
    setForm({
      word: item.word,
      translation: item.translation,
      romanization: item.romanization ?? "",
      partOfSpeech: item.partOfSpeech ?? "",
      exampleSentence: item.exampleSentence ?? "",
      exampleTranslation: item.exampleTranslation ?? "",
      notes: item.notes ?? "",
      source: item.source ?? "",
      sourceReference: item.sourceReference ?? "",
      cefrLevel: item.cefrLevel ?? undefined,
      categoryIds: item.categories.map((category) => category.id),
    });
  }

  async function handleDelete(itemId: number) {
    if (!window.confirm("Usunąć tę fiszkę?")) return;
    await deleteVocabularyItem(itemId);
    await load();
  }

  return (
    <main className="container vocabulary-page">
      <button className="back-button" type="button" onClick={onBack}>← Powrót do kursów</button>
      <section className="vocabulary-heading">
        <div>
          <p className="vocabulary-kicker">Korean – Personal Vocabulary</p>
          <h2>Moje słownictwo</h2>
        </div>
        <div className="vocabulary-heading-actions">
          <button type="button" onClick={onStudy}>Rozpocznij naukę</button>
          <button type="button" onClick={() => void handleResetAll()}>Usuń wszystkie powtórki</button>
          <button type="button" onClick={() => setShowBulk((value) => !value)}>Dodaj wiele słów</button>
        </div>
      </section>

      {error && <p className="status error">{error}</p>}
      {success && <p className="status success">{success}</p>}

      <section className="vocabulary-dashboard">
        <article><strong>{items.length}</strong><span>Wszystkie słówka</span></article>
        <article><strong>{items.filter((item) => item.progress.nextReviewAt <= new Date().toISOString()).length}</strong><span>Do powtórki</span></article>
        <article><strong>{items.filter((item) => item.progress.repetitionCount === 0).length}</strong><span>Nowe</span></article>
        <article><strong>{items.filter((item) => item.progress.masteryLevel >= 4).length}</strong><span>Opanowane</span></article>
      </section>

      {showBulk && (
        <form className="vocabulary-panel" onSubmit={handleBulkSubmit}>
          <h3>Dodaj wiele słów</h3>
          <textarea value={bulkText} onChange={(event) => setBulkText(event.target.value)} rows={8} placeholder={"학교 - szkoła\n물 - woda\n사람 - osoba"} />
          <button type="submit">Dodaj fiszki</button>
        </form>
      )}

      <form className="vocabulary-panel vocabulary-add-form" onSubmit={handleSubmit}>
        <h3>{editing ? "Edytuj słówko" : "Szybkie dodawanie"}</h3>
        <div className="vocabulary-form-grid">
          <label>Koreańskie słowo<input required value={form.word} onChange={(event) => setForm({ ...form, word: event.target.value })} /></label>
          <label>Tłumaczenie (np. angielskie)<input required value={form.translation} onChange={(event) => setForm({ ...form, translation: event.target.value })} /></label>
          <label>Romanizacja<input value={form.romanization ?? ""} onChange={(event) => setForm({ ...form, romanization: event.target.value })} /></label>
          <label>Poziom CEFR
            <select value={form.cefrLevel ?? ""} onChange={(event) => setForm({ ...form, cefrLevel: event.target.value || undefined })}>
              <option value="">Nie ustawiono</option>
              <option value="A1">A1 — początkujący</option>
              <option value="A2">A2 — podstawowy</option>
              <option value="B1">B1 — średniozaawansowany</option>
              <option value="B2">B2 — wyższy średniozaawansowany</option>
            </select>
          </label>
          <label>Zdanie po koreańsku<input value={form.exampleSentence ?? ""} onChange={(event) => setForm({ ...form, exampleSentence: event.target.value })} /></label>
        </div>
        <div className="vocabulary-form-actions">
          {editing && <button type="button" onClick={resetForm}>Anuluj</button>}
          <button type="submit">{editing ? "Zapisz zmiany" : "Dodaj słówko"}</button>
        </div>
      </form>

      <section className="vocabulary-panel">
        <div className="vocabulary-toolbar">
          <input aria-label="Szukaj" value={search} onChange={(event) => setSearch(event.target.value)} placeholder="Szukaj po koreańskim lub polskim" />
          <select value={categoryFilter} onChange={(event) => setCategoryFilter(event.target.value === "all" ? "all" : Number(event.target.value))}>
            <option value="all">Wszystkie kategorie</option>
            {categories.map((category) => <option key={category.id} value={category.id}>{category.name}</option>)}
          </select>
          <select value={statusFilter} onChange={(event) => setStatusFilter(event.target.value as typeof statusFilter)}>
            <option value="all">Wszystkie statusy</option>
            <option value="new">Nowe</option>
            <option value="due">Do powtórki</option>
            <option value="mastered">Opanowane</option>
          </select>
          <select value={levelFilter} onChange={(event) => setLevelFilter(event.target.value as typeof levelFilter)}>
            <option value="all">Poziom</option>
            <option value="A1">A1</option>
            <option value="A2">A2</option>
            <option value="B1">B1</option>
            <option value="B2">B2</option>
          </select>
          <select value={sort} onChange={(event) => setSort(event.target.value as typeof sort)}>
            <option value="newest">Najnowsze</option>
            <option value="mastery">Po poziomie opanowania</option>
          </select>
          <button type="button" onClick={handleCreateCategory}>Dodaj kategorię</button>
          {categoryFilter !== "all" && (
            <button type="button" onClick={() => void handleCopyCategory(Number(categoryFilter))}>Dodaj kategorię do fiszek</button>
          )}
        </div>

        {selected.length > 0 && (
          <div className="vocabulary-bulk-actions">
            <span>Zaznaczono: {selected.length}</span>
            <select value={bulkCategory} onChange={(event) => setBulkCategory(event.target.value === "" ? "" : Number(event.target.value))}>
              <option value="">Wybierz kategorię</option>
              {categories.map((category) => <option key={category.id} value={category.id}>{category.name}</option>)}
            </select>
            <button type="button" onClick={() => void handleBulkCategory()}>Przypisz</button>
          </div>
        )}

        {loading ? <p className="status">Ładowanie słownictwa...</p> : (
          <div className="vocabulary-list">
            {pagedItems.map((item) => (
              <article className="vocabulary-row" key={item.id}>
                <input type="checkbox" checked={selected.includes(item.id)} onChange={(event) => setSelected((current) => event.target.checked ? [...current, item.id] : current.filter((id) => id !== item.id))} aria-label={`Zaznacz ${item.word}`} />
                <div className="vocabulary-word"><strong>{item.word}</strong>{item.romanization && <span>{item.romanization}</span>}</div>
                <div className="vocabulary-translation">{item.translation}</div>
                <div className="vocabulary-tags">
                  {item.cefrLevel && <span className="vocabulary-level">{item.cefrLevel}</span>}
                  {item.categories.map((category) => <span key={category.id}>{category.name}</span>)}
                </div>
                <div className="vocabulary-row-actions">
                  <button type="button" onClick={() => void speakKorean(item.word)}>🔊</button>
                  <button type="button" onClick={() => startEdit(item)}>Edytuj</button>
                  <button type="button" onClick={() => void handleResetItem(item.id)}>Resetuj</button>
                  <button type="button" className="vocabulary-delete" onClick={() => void handleDelete(item.id)}>Usuń</button>
                </div>
              </article>
            ))}
            {filtered.length === 0 && <p className="status">Brak pasujących słówek.</p>}
          </div>
        )}
        {pageCount > 1 && (
          <nav className="vocabulary-pagination" aria-label="Strony słownictwa">
            {Array.from({ length: pageCount }, (_, index) => index + 1).map((pageNumber) => (
              <button
                type="button"
                key={pageNumber}
                className={pageNumber === safePage ? "active" : undefined}
                onClick={() => setPage(pageNumber)}
              >
                {pageNumber}
              </button>
            ))}
          </nav>
        )}
      </section>
    </main>
  );
}
