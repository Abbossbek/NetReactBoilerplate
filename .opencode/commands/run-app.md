---
description: Run the full app via the Aspire App Host
---

Start the .NET Aspire App Host. It will spin up:
- PostgreSQL in Docker (via `Aspire.Hosting.Azure.PostgreSQL`)
- The Web API on a random HTTPS port
- The Vite dev server on the port read from `PORT`
- The Aspire Dashboard on a local URL printed to the console

## Steps

1. **Pre-flight**
   - Docker is running: `docker version` should not error.
   - No stale processes on the Aspire ports: `dotnet build NetReactBoilerplate.slnx`.

2. **Start the App Host** (foreground; Ctrl+C to stop):
   ```bash
   dotnet run --project src/AppHost
   ```

3. **Watch for these log lines** to confirm the app is up:
   - `Now listening on: https://localhost:<port>` (Web)
   - `Network listener on: http://localhost:<port>` (Vite)
   - `Dashboard: http://localhost:15000` (Aspire Dashboard)

4. **First-time DB init** — the initialiser runs on startup and seeds the `administrator@localhost` user (password: `Administrator1!`). Log in once to confirm auth works.

5. **Stop** — Ctrl+C in the terminal, or `docker compose down` if you want to clean up containers.

## Troubleshooting

- If Aspire says `Container is unhealthy`, check Docker logs: `docker logs <container>`.
- If the Vite proxy can't reach the API, ensure the Web resource is up first (`WaitFor(web)` handles this).
- If the dashboard URL doesn't open, your firewall may be blocking the port. Check `%APPDATA%\Microsoft\Windows\INetCookies\Low\`.
