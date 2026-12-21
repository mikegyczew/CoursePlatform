import { useEffect, useRef, useState } from "react";
import {
  exchangeSsoCode,
  saveAuth,
} from "../services/authService";

interface SsoCallbackPageProps {
  onLogin: () => void;
}

export function SsoCallbackPage({ onLogin }: SsoCallbackPageProps) {
  const started = useRef(false);
  const [error, setError] = useState<string | null>(() => {
    const callbackUrl = new URL(window.location.href);
    if (callbackUrl.searchParams.has("error")) {
      return "Nie udało się potwierdzić logowania w Portfolio Hub. Wróć do Hub i spróbuj ponownie.";
    }

    return callbackUrl.searchParams.has("code")
      ? null
      : "Brakuje jednorazowego kodu logowania SSO.";
  });

  useEffect(() => {
    if (started.current) {
      return;
    }
    started.current = true;

    const callbackUrl = new URL(window.location.href);
    const code = callbackUrl.searchParams.get("code");
    const hasError = callbackUrl.searchParams.has("error");
    window.history.replaceState({}, "", "/");

    if (!code || hasError) {
      return;
    }

    void exchangeSsoCode(code)
      .then((auth) => {
        saveAuth(auth);
        onLogin();
      })
      .catch((cause: unknown) => {
        setError(
          cause instanceof Error
            ? cause.message
            : "Nie udało się dokończyć logowania SSO."
        );
      });
  }, [onLogin]);

  return (
    <main className="login-page">
      <div className="login-card">
        <h1>Logowanie Portfolio Hub</h1>
        {error ? (
          <>
            <p className="login-error" role="alert">{error}</p>
            <a href="/">Wróć do logowania</a>
          </>
        ) : (
          <p className="login-notice" role="status">
            Kończę bezpieczne logowanie...
          </p>
        )}
      </div>
    </main>
  );
}
