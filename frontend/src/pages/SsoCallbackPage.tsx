import { useEffect, useRef, useState } from "react";
import {
  checkBackendHealth,
  exchangeSsoCode,
  saveAuth,
} from "../services/authService";

const LOGIN_TIMEOUT_MS = 60_000;

interface SsoCallbackPageProps {
  onLogin: () => void;
}

export function SsoCallbackPage({ onLogin }: SsoCallbackPageProps) {
  const started = useRef(false);
  const [secondsLeft, setSecondsLeft] = useState(60);
  const [stage, setStage] = useState<"checking-backend" | "exchanging">(
    "checking-backend"
  );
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

    const controller = new AbortController();
    const startedAt = Date.now();
    const countdown = window.setInterval(() => {
      setSecondsLeft(
        Math.max(0, Math.ceil((LOGIN_TIMEOUT_MS - (Date.now() - startedAt)) / 1000))
      );
    }, 250);
    const timeout = window.setTimeout(() => {
      controller.abort();
      setError("Logowanie SSO trwa dłużej niż minutę. Spróbuj ponownie.");
    }, LOGIN_TIMEOUT_MS);

    void (async () => {
      try {
        await checkBackendHealth(controller.signal);
        if (controller.signal.aborted) {
          return;
        }

        setStage("exchanging");
        const auth = await exchangeSsoCode(code, controller.signal);
        if (controller.signal.aborted) {
          return;
        }

        saveAuth(auth);
        onLogin();
      } catch (cause: unknown) {
        if (controller.signal.aborted) {
          return;
        }
        setError(
          cause instanceof Error
            ? cause.message
            : "Nie udało się dokończyć logowania SSO."
        );
      } finally {
        window.clearInterval(countdown);
        window.clearTimeout(timeout);
      }
    })();

    return () => {
      controller.abort();
      window.clearInterval(countdown);
      window.clearTimeout(timeout);
    };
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
          <section className="sso-progress" role="status" aria-live="polite">
            <div className="sso-orbit" aria-hidden="true">
              <span className="sso-orbit-core" />
              <span className="sso-orbit-dot sso-orbit-dot-one" />
              <span className="sso-orbit-dot sso-orbit-dot-two" />
            </div>
            <h2>{stage === "checking-backend" ? "Sprawdzam połączenie" : "Potwierdzam logowanie"}</h2>
            <p className="sso-progress-step sso-progress-complete">
              <span aria-hidden="true">✓</span> Frontend działa
            </p>
            <p className="sso-progress-step">
              <span className={stage === "exchanging" ? "sso-step-complete" : "sso-step-pending"} aria-hidden="true">
                {stage === "exchanging" ? "✓" : "·"}
              </span>
              {stage === "checking-backend"
                ? "Sprawdzam backend..."
                : "Backend działa — kończę bezpieczne logowanie"}
            </p>
            <p className="sso-countdown">
              Pozostały czas <strong>00:{String(secondsLeft).padStart(2, "0")}</strong>
            </p>
          </section>
        )}
      </div>
    </main>
  );
}
