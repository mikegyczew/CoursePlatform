# Portfolio Hub SSO

The backend accepts Portfolio Hub tickets at `POST /sso/consume` as a
`ticket` form field (`application/x-www-form-urlencoded`). A successful
request redirects to the fixed frontend callback with a short-lived,
single-use code. The frontend sends that code in the JSON body to
`POST /sso/exchange`; it is never sent to the exchange endpoint in a URL.

Portfolio Hub can poll `GET /sso/status` from its server with
`Authorization: Bearer <PORTFOLIO_HUB_SSO_SECRET>`. A successful response is
`{"status":"online"}` or `{"status":"offline"}`. Missing/invalid credentials
return 401; missing backend secret configuration returns 503. Do not call this
endpoint from browser code or expose the shared secret to users. Status is
online while at least one valid session exists for the configured SSO user;
it becomes offline on logout or when all session tokens expire (12 hours).
Polling responses use `Cache-Control: no-store`.

The frontend notifies the backend on logout through `POST /api/auth/logout`.
If that notification cannot reach the backend, the session is considered
offline when its token expires.

Configure the Render backend environment variable
`PORTFOLIO_HUB_SSO_SECRET` with the same random secret as
`Wake__Sso__course-platform__SharedSecret` in Portfolio Hub. The secret must
be at least 32 bytes. It is read only from the process environment.

At startup, the backend seeds one confirmed SSO demo account if the configured
email/name is not already present. By default, subject `TestUser` maps to the
account `testuser@courseplatform.local`. Its password is randomly generated
and not exposed, so the account is intended for SSO. If multiple confirmed
accounts already have the configured name, SSO rejects the ticket rather than
choosing one. To associate SSO with another account, configure
`PortfolioHubSso__DemoUserEmail` with its exact email. To select another
subject, set `PortfolioHubSso__AllowedSubject` on the backend. The callback URL defaults to
`https://courseplatformfront.onrender.com/sso/callback`; an override using
`PortfolioHubSso__FrontendCallbackUrl` is accepted only for that exact HTTPS
origin and callback path.

The database migration adds persistent replay protection and one-time
exchange-code storage. Apply the migration to the backend database before
using SSO.
