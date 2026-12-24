export interface AuthResponse {
  token: string;
  userId: number;
  email: string;
  name: string;
  role: string;
}

export interface AuthUser {
  userId: number;
  email: string;
  name: string;
  role: string;
}

export const AUTH_REQUIRED_EVENT = "auth:required";

const API_BASE = (import.meta.env.VITE_API_URL ?? "").trim();
const API_URL = API_BASE
  ? `${API_BASE.replace(/\/$/, "")}/api`
  : "/api";
const SSO_API_URL = API_BASE
  ? `${API_BASE.replace(/\/$/, "")}/sso`
  : "/sso";

export async function login(
  email: string,
  password: string
): Promise<AuthResponse> {
  let response: Response;
  try {
    response = await fetch(`${API_URL}/auth/login`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        email,
        password,
      }),
    });
  } catch {
    throw new Error(
      "Nie można połączyć się z backendem. Sprawdź, czy serwer działa, i spróbuj ponownie."
    );
  }

  if (!response.ok) {
    if (response.status >= 500) {
      throw new Error(
        "Backend nie może teraz obsłużyć logowania. Sprawdź, czy baza danych działa."
      );
    }
    throw new Error("Nieprawidłowy email lub hasło.");
  }

  return response.json();
}

export async function checkBackendHealth(signal?: AbortSignal): Promise<void> {
  let response: Response;
  try {
    response = await fetch(`${API_URL}/courses`, { signal });
  } catch {
    throw new Error(
      "Nie można połączyć się z backendem. Spróbuj ponownie."
    );
  }

  if (!response.ok) {
    throw new Error("Backend CoursePlatform jest obecnie niedostępny.");
  }
}

export async function exchangeSsoCode(
  code: string,
  signal?: AbortSignal
): Promise<AuthResponse> {
  let response: Response;
  try {
    response = await fetch(`${SSO_API_URL}/exchange`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({ code }),
      signal,
    });
  } catch {
    throw new Error(
      "Nie można połączyć się z backendem. Spróbuj ponownie."
    );
  }

  if (!response.ok) {
    throw new Error(
      response.status >= 500
        ? "Logowanie SSO jest obecnie niedostępne."
        : "Kod logowania SSO jest nieprawidłowy lub wygasł."
    );
  }

  const data: unknown = await response.json();
  if (
    typeof data !== "object"
    || data === null
    || !("token" in data)
    || !("userId" in data)
    || !("email" in data)
    || !("name" in data)
    || !("role" in data)
    || typeof data.token !== "string"
    || !data.token
    || typeof data.userId !== "number"
    || typeof data.email !== "string"
    || typeof data.name !== "string"
    || typeof data.role !== "string"
  ) {
    throw new Error("Backend zwrócił nieprawidłowe dane logowania SSO.");
  }

  return {
    token: data.token,
    userId: data.userId,
    email: data.email,
    name: data.name,
    role: data.role,
  };
}

export async function register(
  name: string,
  email: string
): Promise<void> {
  const response = await fetch(`${API_URL}/auth/register`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      name,
      email,
    }),
  });

  if (!response.ok) {
    const problem = await response.json().catch(() => null) as
      | { title?: string }
      | null;
    throw new Error(
      problem?.title ?? "Nie udało się rozpocząć rejestracji."
    );
  }
}

export async function confirmEmail(
  token: string,
  password: string
): Promise<AuthResponse> {
  const response = await fetch(`${API_URL}/auth/confirm-email`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({ token, password }),
  });

  if (!response.ok) {
    const problem = await response.json().catch(() => null) as
      | { title?: string }
      | null;
    throw new Error(
      problem?.title ?? "Nie udało się potwierdzić adresu email."
    );
  }

  return response.json();
}

export async function requestPasswordReset(email: string): Promise<void> {
  const response = await fetch(`${API_URL}/auth/forgot-password`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({ email }),
  });

  if (!response.ok) {
    const problem = await response.json().catch(() => null) as
      | { title?: string }
      | null;
    throw new Error(
      problem?.title ?? "Nie udało się wysłać prośby o zmianę hasła."
    );
  }
}

export async function resetPassword(
  token: string,
  password: string
): Promise<void> {
  const response = await fetch(`${API_URL}/auth/reset-password`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({ token, password }),
  });

  if (!response.ok) {
    const problem = await response.json().catch(() => null) as
      | { title?: string }
      | null;
    throw new Error(
      problem?.title ?? "Nie udało się zmienić hasła."
    );
  }
}

export function saveAuth(data: AuthResponse) {
  localStorage.setItem("authToken", data.token);
  localStorage.setItem("authUser", JSON.stringify({
    userId: data.userId,
    email: data.email,
    name: data.name,
    role: data.role,
  }));
}

export function getAuthToken(): string | null {
  return localStorage.getItem("authToken");
}

export function getAuthUser(): AuthUser | null {
  const data = localStorage.getItem("authUser");

  if (!data) {
    return null;
  }

  try {
    const user: unknown = JSON.parse(data);
    if (
      typeof user !== "object"
      || user === null
      || !("userId" in user)
      || !("email" in user)
      || !("name" in user)
      || !("role" in user)
      || typeof user.userId !== "number"
      || typeof user.email !== "string"
      || typeof user.name !== "string"
      || typeof user.role !== "string"
    ) {
      return null;
    }

    return {
      userId: user.userId,
      email: user.email,
      name: user.name,
      role: user.role,
    };
  } catch {
    return null;
  }
}

export function logout() {
  const token = getAuthToken();
  if (token) {
    void fetch(`${API_URL}/auth/logout`, {
      method: "POST",
      headers: {
        Authorization: `Bearer ${token}`,
      },
    }).then((response) => {
      if (!response.ok && response.status !== 401) {
        console.error(
          "Could not end the backend session; it will expire with the token."
        );
      }
    }).catch((error: unknown) => {
      console.error(
        "Could not notify the backend about logout; the session will expire with the token.",
        error
      );
    });
  }

  localStorage.removeItem("authToken");
  localStorage.removeItem("authUser");
}

export function handleUnauthorized() {
  logout();
  window.dispatchEvent(new Event(AUTH_REQUIRED_EVENT));
}
