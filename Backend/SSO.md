# Portfolio Hub SSO

The backend accepts Portfolio Hub tickets at `POST /sso/consume` as a
`ticket` form field (`application/x-www-form-urlencoded`). A successful
request redirects to the fixed frontend callback with a short-lived,
single-use code. The frontend sends that code in the JSON body to
`POST /sso/exchange`; it is never sent to the exchange endpoint in a URL.

Configure the Render backend environment variable
`PORTFOLIO_HUB_SSO_SECRET` with the same random secret as
`Wake__Sso__course-platform__SharedSecret` in Portfolio Hub. The secret must
be at least 32 bytes. It is read only from the process environment.

By default, the configured demo subject `TestUser` is matched to one existing,
confirmed account whose name is exactly `TestUser`. If multiple confirmed
accounts have that name, SSO rejects the ticket. To avoid ambiguous display
names, configure `PortfolioHubSso__DemoUserEmail` with the exact email of the
existing, confirmed demo account. An email address can also be the configured
subject. SSO does not create accounts. To select another configured subject,
set `PortfolioHubSso__AllowedSubject` on the backend. The callback URL defaults to
`https://courseplatformfront.onrender.com/sso/callback`; an override using
`PortfolioHubSso__FrontendCallbackUrl` is accepted only for that exact HTTPS
origin and callback path.

The database migration adds persistent replay protection and one-time
exchange-code storage. Apply the migration to the backend database before
using SSO.
