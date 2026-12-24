// @vitest-environment jsdom

import { cleanup, render } from "@testing-library/react";
import { afterEach, describe, expect, it, vi } from "vitest";
import { SsoCallbackPage } from "./SsoCallbackPage";
import { logout } from "../services/authService";

afterEach(() => {
  cleanup();
  vi.unstubAllGlobals();
  localStorage.clear();
  window.history.replaceState({}, "", "/");
});

describe("SSO callback", () => {
  it("notifies the backend when ending a session", () => {
    localStorage.setItem("authToken", "test-token");
    const fetchMock = vi.fn().mockResolvedValue(
      new Response(null, { status: 204 })
    );
    vi.stubGlobal("fetch", fetchMock);

    logout();

    expect(fetchMock).toHaveBeenCalledWith(
      "/api/auth/logout",
      {
        method: "POST",
        headers: {
          Authorization: "Bearer test-token",
        },
      }
    );
    expect(localStorage.getItem("authToken")).toBeNull();
    expect(localStorage.getItem("authUser")).toBeNull();
  });

  it("shows a clear error for a ticket rejected by the backend", async () => {
    window.history.replaceState({}, "", "/sso/callback?error=sso_failed");
    const fetchMock = vi.fn();
    vi.stubGlobal("fetch", fetchMock);
    const onLogin = vi.fn();

    const { findByRole } = render(
      <SsoCallbackPage onLogin={onLogin} />
    );

    const error = await findByRole("alert");
    expect(error.textContent).toContain(
      "Nie udało się potwierdzić logowania w Portfolio Hub."
    );
    expect(window.location.pathname).toBe("/");
    expect(window.location.search).toBe("");
    expect(fetchMock).not.toHaveBeenCalled();
    expect(onLogin).not.toHaveBeenCalled();
  });

  it("shows a clear error for an invalid code without saving a partial session", async () => {
    window.history.replaceState({}, "", "/sso/callback?code=invalid-code");
    const fetchMock = vi.fn()
      .mockResolvedValueOnce(new Response("[]", { status: 200 }))
      .mockResolvedValueOnce(new Response("", { status: 401 }));
    vi.stubGlobal("fetch", fetchMock);
    const onLogin = vi.fn();

    const { findByRole } = render(
      <SsoCallbackPage onLogin={onLogin} />
    );

    const error = await findByRole("alert");
    expect(error.textContent).toContain(
      "Kod logowania SSO jest nieprawidłowy lub wygasł."
    );
    expect(window.location.pathname).toBe("/");
    expect(window.location.search).toBe("");
    expect(fetchMock).toHaveBeenNthCalledWith(
      1,
      "/api/courses",
      expect.objectContaining({ signal: expect.any(AbortSignal) })
    );
    expect(fetchMock).toHaveBeenNthCalledWith(
      2,
      "/sso/exchange",
      expect.objectContaining({
        method: "POST",
        body: JSON.stringify({ code: "invalid-code" }),
      })
    );
    expect(localStorage.getItem("authToken")).toBeNull();
    expect(localStorage.getItem("authUser")).toBeNull();
    expect(onLogin).not.toHaveBeenCalled();
  });

  it("does not exchange an SSO code when the backend health check fails", async () => {
    window.history.replaceState({}, "", "/sso/callback?code=valid-code");
    const fetchMock = vi.fn().mockResolvedValue(
      new Response("", { status: 503 })
    );
    vi.stubGlobal("fetch", fetchMock);
    const onLogin = vi.fn();

    const { findByRole } = render(
      <SsoCallbackPage onLogin={onLogin} />
    );

    expect((await findByRole("alert")).textContent).toContain(
      "Backend CoursePlatform jest obecnie niedostępny."
    );
    expect(fetchMock).toHaveBeenCalledTimes(1);
    expect(onLogin).not.toHaveBeenCalled();
    expect(localStorage.getItem("authToken")).toBeNull();
  });

  it("shows the animated status while checking the frontend and backend", () => {
    window.history.replaceState({}, "", "/sso/callback?code=valid-code");
    const fetchMock = vi.fn().mockReturnValue(new Promise(() => {}));
    vi.stubGlobal("fetch", fetchMock);

    const { getByRole, getByText } = render(
      <SsoCallbackPage onLogin={vi.fn()} />
    );

    expect(getByRole("status").textContent).toContain("Frontend działa");
    expect(getByRole("status").textContent).toContain("Sprawdzam backend...");
    expect(getByText("00:60").textContent).toBe("00:60");
  });
});
