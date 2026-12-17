# Octo'Con – The Space for Everyone

Website der Convention **Octo'Con** (Cosplay, Pen & Paper, Gaming, Trading Card Games, Anime & Manga, Technik, Kunst und Shops) in der Stadthalle Rheine. Sie ersetzt die bisherige Google-Sites-Seite und soll schrittweise zu einer Plattform mit eigenem Ticketshop, CMS und Adminbereich ausgebaut werden.

## Stack

- ASP.NET Core MVC, .NET 10 (`net10.0`), C# mit Nullable Reference Types
- Razor Views, Bootstrap 5 und jQuery (lokal unter `wwwroot/lib`)
- Eigenes Corporate Design in `wwwroot/css/site.css`
- Noch keine Datenbank, Inhalte werden im Code gepflegt
- Hosting auf Cloudflare Workers als statische Seite: Die Razor-Seiten werden beim Deploy zu HTML gerendert (`scripts/build-static.sh`). Docker-Betrieb auf eigenem Server ist als Option vorbereitet.

## Architektur

| Ordner | Inhalt |
| --- | --- |
| `Program.cs` | App-Start, Middleware-Pipeline, Sicherheits-Header (CSP usw.) |
| `Controllers/HomeController.cs` | Routen `/`, `/ticketshop`, `/faq`, `/impressum`, `/datenschutz` |
| `Models/` | View-Modelle (`EventInfo`, `Faq`, `Impressum`, `TicketshopPageModel`) |
| `Data/SiteContent.cs` | Alle redaktionellen Inhalte an einer Stelle (Event, Ticketshop, FAQ, Impressum) |
| `Views/` | Razor-Views, gemeinsames Layout in `Views/Shared/_Layout.cshtml` |
| `wrangler.jsonc`, `scripts/build-static.sh`, `worker/` | Cloudflare-Deploy: statischer Build nach `dist/`, Sicherheits-Header über `dist/_headers` |
| `Dockerfile`, `deploy/` | Container-Build, Docker Compose mit Caddy als HTTPS-Proxy, Beispiel-Konfiguration |
| `wwwroot/` | Statische Dateien: CSS (`css/site.css`, `css/fonts.css`), JS, Schriften (`fonts/`), Bilder (`img/`), Bibliotheken (`lib/`) |

Wichtige Punkte:

- **Eventdatum** wird nur in `SiteContent.Event.Date` gepflegt. `EventInfo.IsPast` (Zeitzone Europe/Berlin) schaltet Startseite, Ticketshop-Status und FAQ-Antwort automatisch auf „Nächster Termin folgt“ um, sobald der Termin vorbei ist.
- **HTML-Felder** (`FaqItem.AnswerHtml`, `FaqRule.TextHtml`) werden mit `Html.Raw` ausgegeben. Sie dürfen nur redaktionelle Inhalte enthalten. Für ein CMS ist ein HTML-Sanitizer Pflicht.
- **Bilder**: Fotos und Maskottchen liegen als WebP vor, `banner.jpg` dient als `og:image`. Die PNG-Originale sind über die Git-Historie verfügbar (Commit `15e3314`).
- **Galerie**: Fotos der Octo'Con 2026 in `wwwroot/img/galerie/` (je `NAME.webp` mit max. 1600 px für die Lightbox und `NAME-klein.webp` mit max. 720 px fürs Raster). Gepflegt in `SiteContent.Event.Gallery` mit Alt-Text, Bildunterschrift und Fotograf:in; `Portrait`/`Wide` steuern die Kachelgröße (Raster lückenlos halten: Summe der Zellen durch 3 teilbar). Originale liegen im Google-Drive-Ordner „OctoCon_2026“ (ericsmarkus, Niklas Kobe, Sanji Photography), nicht im Repo.
- **Hero-Video**: `wwwroot/video/hero-drohne.mp4` (Drohnenclip, 1280 px, 24 fps, ohne Ton, vor- und rückwärts als Loop, ca. 2 MB, selbst gehostet). Bei „Bewegung reduzieren“ hält `site.js` das Video an, dann ist nur das Poster sichtbar. Große Rohvideos nicht ins Repo legen.

## Einrichtung

Voraussetzung: .NET SDK 10 oder neuer.

```powershell
dotnet restore
dotnet run --launch-profile https
```

- HTTP: http://localhost:5292
- HTTPS: https://localhost:7212 (Entwicklungszertifikat ggf. mit `dotnet dev-certs https --trust` einrichten)

## Deployment (Produktion, Cloudflare)

Cloudflare Workers kann keine .NET-App ausführen. Deshalb rendert `scripts/build-static.sh` alle Seiten vorab zu statischem HTML:

1. installiert bei Bedarf das .NET 10 SDK (im Cloudflare-Build ist keins vorhanden),
2. veröffentlicht die App, startet sie kurz lokal und speichert `/`, `/ticketshop`, `/faq`, `/impressum`, `/datenschutz` und die 404-Seite als HTML in `dist/`,
3. kopiert `wwwroot` dazu, prüft, dass jeder lokale Link eine Datei hat, und schreibt `_headers` (CSP, HSTS usw. wie in `Program.cs`) und `_redirects`.

`npx wrangler deploy` führt das Skript über `build.command` in `wrangler.jsonc` automatisch aus und lädt `dist/` hoch. Ein Push auf `master` löst über Cloudflare Workers Builds den Deploy aus.

Einstellungen im Cloudflare-Dashboard (*Workers & Pages* → Projekt → *Settings* → *Build*):

- Build command: leer lassen
- Deploy command: `npx wrangler deploy`
- Der Worker-Name im Dashboard muss mit `name` in `wrangler.jsonc` übereinstimmen (aktuell `octocon`)

Domain: **https://octocon-rheine.de** (kanonisch, in `SiteContent.SiteUrl` für Canonical- und OG-Tags). `octocon-rheine.de` und `www.octocon-rheine.de` sind im Worker unter *Settings → Domains & Routes* als Custom Domains eingetragen (bewusst nicht in `wrangler.jsonc`, damit ein Deploy die Dashboard-Einstellungen nicht überschreibt). `www` leitet per Redirect Rule auf die Hauptdomain weiter.

Lokal testen: `bash scripts/build-static.sh` (Git Bash), danach liegt die fertige Seite in `dist/`.

Wichtig bei statischem Hosting:

- Inhalte, die vom Datum abhängen (`EventInfo.IsPast`), werden beim Build festgelegt. Nach dem Eventtag einmal neu deployen (*Deployments* → *Retry* oder leerer Commit).
- Neue Seiten müssen in `PAGES` im Skript und in `wwwroot/sitemap.xml` eingetragen werden.
- Ticketshop, Formulare und Adminbereich brauchen später eine Server-Komponente (z. B. Workers-Funktionen oder der Docker-Betrieb unten).

## Deployment (Option: eigener Server mit Docker)

Aufbau: Browser → Cloudflare (Proxy) → Server: Caddy (Port 443, Cloudflare-Origin-Zertifikat) → App-Container (Port 8080, nicht öffentlich).

Einmalige Einrichtung auf einem Linux-Server (z. B. Ubuntu 24.04 mit Docker Engine und Compose-Plugin):

1. Repo klonen: `git clone https://github.com/WurfelWachter-Organisation/OctoCon.git && cd OctoCon`
2. `cp deploy/.env.example deploy/.env` und `SITE_DOMAINS` auf die echte Domain setzen.
3. In Cloudflare unter *SSL/TLS → Origin Server* ein Origin-Zertifikat erstellen und auf dem Server als `/etc/octocon/certs/origin.pem` und `/etc/octocon/certs/origin-key.pem` ablegen (`chmod 600` für den Schlüssel). Nie ins Repo.
4. In Cloudflare *SSL/TLS → Overview* den Modus **Full (strict)** wählen, unter DNS einen `A`-Eintrag (und ggf. `AAAA`) für Domain und `www` auf die Server-IP setzen, **Proxied** (orange Wolke).
5. Firewall: nur 22 (SSH, am besten nur per Schlüssel), 80 und 443 öffnen. Optional 80/443 nur für die [Cloudflare-IP-Bereiche](https://www.cloudflare.com/ips/) zulassen.
6. Starten: `docker compose -f deploy/compose.yaml up -d --build`

Update nach einem Push:

```bash
cd OctoCon && git pull --ff-only && docker compose -f deploy/compose.yaml up -d --build
```

Lokal prüfen ohne Docker: `dotnet publish -c Release` und die DLL mit `ASPNETCORE_ENVIRONMENT=Production` starten.

## Arbeitsweise mit Git (Laptop und Desktop)

Git ist die verbindliche Quelle für den Projektstand. Zu Beginn jeder Sitzung:

```powershell
git status
git fetch
git pull --ff-only
```

Bei lokalen Änderungen oder Konflikten erst klären, dann ziehen. Nichts verwerfen oder überschreiben. Nach abgeschlossenen und getesteten Schritten committen und pushen. Secrets, API-Schlüssel und Kundendaten gehören nie ins Repo (später über User Secrets bzw. Umgebungsvariablen). `bin/`, `obj/` und `.vs/` sind per `.gitignore` ausgeschlossen.

## Entwicklungsstand (17.12.2026)

- Startseite, Ticketshop-Hinweisseite, FAQ, Impressum, Datenschutz
- Nächste Ausgabe: **21.08.2027**, Stadthalle Rheine, 11–19 Uhr (bestätigt)
- Ticketshop deaktiviert („Der Vorverkauf startet in Kürze“)
- Sicherheits-Header: CSP, X-Frame-Options, X-Content-Type-Options, Referrer-Policy, Permissions-Policy
- Schriften (Baloo 2, Poppins) selbst gehostet unter `wwwroot/fonts` (OFL-Lizenz liegt bei), keine Anfragen an Google
- Bilder optimiert (Hero-Hintergrund 4,8 MB → 21 KB, Banner 3,9 MB → 76 KB, Maskottchen je ~350 KB → ~40 KB)
- Startseite: Galerie mit 12 echten Fotos der Octo'Con 2026 samt Lightbox, Drohnen-Loop im Hero
- Impressum: Kooperationspartner ist die Stadthalle Rheine (Heckhuis Event & Betriebs GmbH), Designteam Jenny und Katja
- Instagram-Links: @octocongermany in Navigation, Footer, Startseite, Ticketshop und Impressum; Designteam (@brandorial, @_katsuco) und Fotografen (ericsmarkus, sanji.photography) verlinkt. Alle Profile am 17.12.2026 geprüft. Für Niklas Kobe ist kein Profil hinterlegt.
- Lageplan zeigt den Stand 2026 mit Hinweis, dass er sich 2027 leicht ändert. Neuen Plan als `wwwroot/img/lageplan.png` ersetzen und den Hinweis in `Views/Home/Index.cshtml` anpassen.

## Entscheidungen

- **17.12.2026:** Das Projekt bleibt bei ASP.NET Core MVC (.NET). Kein Neustart mit Next.js.
- **17.12.2026:** Hosting bleibt bei Cloudflare. Die Seiten werden beim Deploy statisch gerendert. Docker-Setup für einen eigenen Server bleibt als Option im Repo.
- Eventabhängige Texte werden aus `EventInfo` abgeleitet statt fest codiert.

## Offene Aufgaben

- [ ] Datenschutzerklärung juristisch prüfen lassen, AV-Vertrag (DPA) mit Cloudflare abschließen
- [ ] Für Ticketshop/Formulare eine Server-Komponente wählen (Cloudflare Workers mit Datenbank oder eigener Server)
- [ ] Ungenutzte Maskottchen-PNGs (`tako-cosplay`, `-gaming`, `-kunst`, `-pen-paper`, `-retro`) bei Bedarf ebenfalls als WebP umwandeln
- [ ] Eigener Ticketshop als Cloudflare Worker (TypeScript). Plan und offene Entscheidungen: [docs/ticketshop-plan.md](docs/ticketshop-plan.md). Umsetzung zurückgestellt (17.12.2026).
- [ ] Datenbank und CMS/Adminbereich mit Rollen und Rechten
- [ ] Veranstaltungsprogramm, Aussteller-/Künstler-/Gästeverzeichnis, interaktiver Hallenplan
- [ ] Bewerbungsformulare
- [ ] Automatisierte Tests und CI (Build, Tests bei jedem Push)
