export interface VocabularyCategory {
  id: number;
  name: string;
  description: string | null;
}

export interface VocabularyProgress {
  repetitionCount: number;
  errorCount: number;
  easinessFactor: number;
  intervalDays: number;
  nextReviewAt: string;
  lastReviewAt: string | null;
  masteryLevel: number;
}

export interface VocabularyItem {
  id: number;
  languageCode: string;
  word: string;
  translation: string;
  romanization: string | null;
  partOfSpeech: string | null;
  exampleSentence: string | null;
  exampleTranslation: string | null;
  notes: string | null;
  cefrLevel: string | null;
  source: string | null;
  sourceReference: string | null;
  createdAt: string;
  updatedAt: string;
  categories: VocabularyCategory[];
  progress: VocabularyProgress;
}

export interface VocabularyItemsPage {
  items: VocabularyItem[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalItems: number;
  dueItems: number;
  newItems: number;
  masteredItems: number;
}

export interface CreateVocabularyItem {
  word: string;
  translation: string;
  romanization?: string;
  partOfSpeech?: string;
  exampleSentence?: string;
  exampleTranslation?: string;
  notes?: string;
  cefrLevel?: string;
  source?: string;
  sourceReference?: string;
  categoryIds?: number[];
}
