import { getAuthToken, handleUnauthorized } from "./authService";
import type { CreateVocabularyItem, VocabularyCategory, VocabularyItem, VocabularyItemsPage } from "../types/vocabulary";

const API_BASE = (import.meta.env.VITE_API_URL ?? "").trim();
const API_URL = API_BASE ? `${API_BASE.replace(/\/$/, "")}/api` : "/api";

function getAuthHeaders(): HeadersInit {
  const token = getAuthToken();
  if (!token) throw new Error("Brak tokena JWT. Użytkownik nie jest zalogowany.");
  return { "Content-Type": "application/json", Authorization: `Bearer ${token}` };
}

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const response = await fetch(`${API_URL}${path}`, {
    ...options,
    headers: getAuthHeaders(),
  });
  if (response.status === 401) handleUnauthorized();
  if (!response.ok) {
    const problem = await response.json().catch(() => null) as { title?: string } | null;
    throw new Error(problem?.title ?? "Nie udało się wykonać operacji słownictwa.");
  }
  if (response.status === 204) return undefined as T;
  return response.json();
}

export interface VocabularyItemsQuery {
  page: number;
  pageSize: number;
  search?: string;
  categoryId?: number;
  status?: "new" | "due" | "mastered";
  level?: "A1" | "A2" | "B1" | "B2";
  sort?: "newest" | "mastery";
}

export function getVocabularyItems(query: VocabularyItemsQuery): Promise<VocabularyItemsPage> {
  const params = new URLSearchParams();
  Object.entries(query).forEach(([key, value]) => {
    if (value !== undefined && value !== "") params.set(key, String(value));
  });
  return request<VocabularyItemsPage>(`/vocabulary/items?${params.toString()}`);
}

export function getVocabularyCategories(): Promise<VocabularyCategory[]> {
  return request<VocabularyCategory[]>("/vocabulary/categories");
}

export function createVocabularyCategory(name: string, description?: string): Promise<VocabularyCategory> {
  return request<VocabularyCategory>("/vocabulary/categories", {
    method: "POST",
    body: JSON.stringify({ name, description }),
  });
}

export function createVocabularyItem(item: CreateVocabularyItem): Promise<VocabularyItem> {
  return request<VocabularyItem>("/vocabulary/items", {
    method: "POST",
    body: JSON.stringify(item),
  });
}

export function createVocabularyItems(items: CreateVocabularyItem[]): Promise<VocabularyItem[]> {
  return request<VocabularyItem[]>("/vocabulary/items/bulk", {
    method: "POST",
    body: JSON.stringify({ items }),
  });
}

export function updateVocabularyItem(id: number, item: CreateVocabularyItem): Promise<VocabularyItem> {
  return request<VocabularyItem>(`/vocabulary/items/${id}`, {
    method: "PUT",
    body: JSON.stringify(item),
  });
}

export function deleteVocabularyItem(id: number): Promise<void> {
  return request<void>(`/vocabulary/items/${id}`, { method: "DELETE" });
}

export function getDueVocabularyItems(level?: "A1" | "A2" | "B1" | "B2"): Promise<VocabularyItem[]> {
  const query = level ? `?level=${encodeURIComponent(level)}` : "";
  return request<VocabularyItem[]>(`/vocabulary/due${query}`);
}

export function getStudyVocabularyItems(level: "A1" | "A2" | "B1" | "B2"): Promise<VocabularyItem[]> {
  return request<VocabularyItem[]>(`/vocabulary/study?level=${encodeURIComponent(level)}`);
}

export function reviewVocabularyItem(id: number, rating: number): Promise<unknown> {
  return request<unknown>(`/vocabulary/items/${id}/review`, {
    method: "POST",
    body: JSON.stringify({ rating }),
  });
}

export function resetVocabularyReview(id: number): Promise<void> {
  return request<void>(`/vocabulary/items/${id}/reviews/reset`, { method: "POST" });
}

export function resetAllVocabularyReviews(): Promise<{ deleted: number }> {
  return request<{ deleted: number }>("/vocabulary/reviews/reset", { method: "POST" });
}

export function copyVocabularyCategory(sourceCategoryId: number, personalCategoryId: number): Promise<{ copied: number }> {
  return request<{ copied: number }>("/vocabulary/items/copy-category", {
    method: "POST",
    body: JSON.stringify({ sourceCategoryId, personalCategoryId }),
  });
}

export function bulkAssignCategories(itemIds: number[], categoryIds: number[]): Promise<void> {
  return request<void>("/vocabulary/items/bulk/categories", {
    method: "POST",
    body: JSON.stringify({ itemIds, categoryIds }),
  });
}
