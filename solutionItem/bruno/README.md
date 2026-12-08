# Janus — Bruno

Collection path: `solutionItem/bruno/Janus`

1. Open Bruno → **Open Collection** → select the `Janus` folder.
2. Choose environment **Local** (`environments/Local.bru`).
3. Run **Users → Register platform user**, then **GET users/me** — `userId` is set automatically.
4. Run **Ledgers → POST ledgers** — `ledgerId` is auto-set.

Variables: `baseUrl` (`https://localhost:7001`), `apiVersion` (`v1`), `apiKey`, `userId`, `ledgerId`.

Regenerate with Postman: `node solutionItem/postman/build-collections.mjs` (also rebuilds Bruno).