# Ticketshop: Architektur- und Umsetzungsplan

Stand: 17.12.2026 · Status: **Entwurf, offene Entscheidungen siehe unten**

Entscheidung vom 17.12.2026: Der eigene Ticketshop wird als **Cloudflare Worker in TypeScript** gebaut. Die Website bleibt ASP.NET Core (.NET 10) und wird als statisches HTML über Cloudflare ausgeliefert. Nächste Convention: **21.08.2027**, Stadthalle Rheine.

## 1. Zielbild

```
Besucher ──► octocon-Website (statisch, Cloudflare)
                │  Link „Tickets kaufen“
                ▼
            tickets.<domain>  ── Cloudflare Worker „octocon-shop“ (Hono, TypeScript)
                │                 ├─ Shop-Seiten (SSR, wenig JS)
                │                 ├─ /api/checkout  → Stripe Checkout Session
                │                 ├─ /webhooks/stripe (Signatur geprüft)
                │                 ├─ /admin  (hinter Cloudflare Access)
                │                 └─ /scan   (Einlass-PWA, hinter Cloudflare Access)
                ├──► D1 (SQLite, Jurisdiction „eu“)  Bestellungen, Tickets, Kontingente
                ├──► Queue „mail“ → Resend (Bestätigung + PDF-Ticket)
                └──► Stripe (Zahlung, Erstattung; Kartendaten nur bei Stripe)
```

- Eigener Worker in `shop/` mit eigener `wrangler.jsonc`. Der Worker der Website (`wrangler.jsonc` im Wurzelordner) bleibt unberührt.
- Eigene Subdomain `tickets.<domain>`, damit Cookies, CSP und Ausfälle vom Rest der Seite getrennt bleiben.

## 2. Technologie

| Baustein | Wahl | Begründung |
| --- | --- | --- |
| Laufzeit | Cloudflare Workers | Entscheidung des Projekts, kein eigener Server nötig |
| Framework | Hono | Klein, für Workers gebaut, Routing, Middleware, JSX für Server-Seiten |
| Sprache | TypeScript (strict) | Typsicherheit, gleiche Typen für API, DB und UI |
| Datenbank | **D1 mit `--jurisdiction=eu`** (Empfehlung, siehe 3.) | Daten nachweislich in der EU, gleiche Plattform, kein Verbindungs-Pooling |
| DB-Zugriff | Drizzle ORM + Migrationen über `wrangler d1 migrations` | Typisierte Abfragen, Migrationen im Repo |
| Validierung | Zod | Jede Eingabe wird serverseitig geprüft |
| Zahlung | Stripe Checkout (gehostet) | Keine Zahlungsdaten bei uns, SCA/3-D-Secure inklusive. PayPal, Karte, Apple/Google Pay und ggf. SEPA/Klarna als Zahlarten **innerhalb** von Stripe, dadurch nur eine Integration |
| Mails | Resend über HTTP-API, Versand über Cloudflare Queue | Wiederholung bei Fehlern, Webhook bleibt schnell |
| PDF | pdf-lib (reines JS) | Läuft in Workers ohne native Abhängigkeiten |
| QR-Codes | reine JS-Bibliothek (z. B. `qrcode-generator`), als Vektor ins PDF | Keine externen Dienste |
| Admin-/Scanner-Login | **Cloudflare Access** (Zero Trust) | Starke Anmeldung (Einmal-Code per Mail oder Google), ohne eigene Passwörter. Rollen in D1, zugeordnet über die geprüfte E-Mail aus dem Access-JWT |
| Kundenkonten (optional) | Magic Link per Mail | Keine Passwörter speichern; Bestellungen per E-Mail zuordnen |
| Tests | Vitest mit `@cloudflare/vitest-pool-workers` | Tests laufen in der echten Workers-Laufzeit mit lokaler D1 |
| CI | GitHub Actions | Typecheck, Lint, Tests bei jedem Push; Deploy nur manuell bzw. von `master` |

**Kosten:** Workers Free reicht nicht, weil dort 10 ms CPU je Anfrage gelten (PDF-Erzeugung braucht mehr) und Queues fehlen. Nötig ist **Workers Paid (ca. 5 US-$/Monat)**. Stripe berechnet Gebühren je Zahlung. Resend hat einen kostenlosen Einstieg. Cloudflare Access ist bis 50 Nutzer kostenlos. Nichts davon wird ohne deine Zustimmung gebucht.

## 3. Datenbank: D1 oder Supabase

| | D1 (EU) | Supabase (Postgres) |
| --- | --- | --- |
| Datenstandort | EU-Jurisdiction, garantiert durch Cloudflare | EU-Region wählbar (z. B. Frankfurt) |
| Anbindung aus Workers | Direktes Binding, keine Verbindungen, keine Secrets | Über HTTP-API oder Postgres-Treiber + Hyperdrive, Zugangsdaten als Secret |
| Transaktionen | `batch()` läuft atomar, keine interaktiven Transaktionen | Volle Transaktionen, `SELECT … FOR UPDATE` |
| Weitere Anbieter / AV-Verträge | keiner zusätzlich | +1 (Supabase) |
| Kosten | im Workers-Paid-Plan enthalten | kostenlos mit Pausierung, Pro ca. 25 US-$/Monat |
| Backups | Time Travel (30 Tage), zusätzlich nächtlicher Export | tägliche Backups (Pro) |
| Größe | bis 10 GB je Datenbank | praktisch unbegrenzt |

**Empfehlung: D1.** Die Datenmenge einer Convention ist klein (einige tausend Bestellungen). Alle kritischen Schreibvorgänge lassen sich als atomare, bedingte Anweisungen in einem `batch()` formulieren (siehe 5.). Es gibt einen Anbieter weniger, keine Zugangsdaten zur Datenbank und weniger Kosten. Supabase lohnt sich erst, wenn später viele Systeme dieselbe Datenbank brauchen oder komplexe Auswertungen in SQL nötig werden.

## 4. Datenmodell (erste Fassung)

- `events` – Ausgabe (Name, Datum, Ort, Verkaufsstatus). Mehrere Ausgaben möglich.
- `ticket_types` – Kategorie je Event: Name, Preis (Cent), MwSt-Satz, `quota`, `sold`, `reserved`, `sale_start`, `sale_end`, max. je Bestellung, Sichtbarkeit, Sortierung. Early Bird = eigene Kategorie mit eigenem Zeitraum und Kontingent.
- `discount_codes` – Code (normalisiert), Prozent oder Betrag, gültige Kategorien, Zeitraum, `max_uses`, `used`.
- `orders` – öffentliche Bestellnummer, Status (`pending`, `paid`, `expired`, `cancelled`, `refunded`, `partially_refunded`), E-Mail, Name, Summen, `stripe_checkout_session_id` (UNIQUE), `stripe_payment_intent_id`, `expires_at`, optional `customer_id`.
- `order_items` – Kategorie, Menge, Einzelpreis, Rabatt.
- `tickets` – je Person ein Ticket: zufällige ID (128 Bit), Kategorie, optional Name, Status (`valid`, `void`), `checked_in_at`, `checked_in_by`.
- `customers` – nur für optionale Konten: E-Mail, Name, Zeitstempel.
- `stripe_events` – verarbeitete Event-IDs (PRIMARY KEY), für Idempotenz.
- `admin_users` – E-Mail (aus Cloudflare Access), Rolle (`admin`, `orga`, `einlass`, `readonly`).
- `audit_log` – wer, wann, was (Erstattung, Storno, Preisänderung, manueller Check-in, Export).

Geldbeträge immer als Ganzzahl in Cent. Zeiten in UTC, Anzeige in Europe/Berlin.

## 5. Kritische Abläufe

### Kontingente ohne Überbuchung

1. Checkout-Anfrage wird mit Zod geprüft, Preise und Rabatte werden **nur serverseitig** berechnet.
2. Ein einziger `batch()` (atomar) reserviert und legt die Bestellung an:
   `UPDATE ticket_types SET reserved = reserved + ?1 WHERE id = ?2 AND sold + reserved + ?1 <= quota AND <Verkaufszeitraum aktiv>`
   Danach wird geprüft, ob jede Anweisung genau eine Zeile geändert hat. Wenn nicht, wird die Reservierung im selben Ablauf zurückgenommen und der Kunde sieht „ausverkauft“. Rabattcodes werden genauso über `used < max_uses` reserviert.
3. Stripe Checkout Session mit `expires_at` = 30 Minuten, `client_reference_id` = Bestell-ID, Idempotency-Key = Bestell-ID.
4. Ein Cron-Trigger (alle 5 Minuten) gibt abgelaufene Reservierungen frei, zusätzlich das Webhook-Event `checkout.session.expired`.

### Zahlung und Webhooks

- `/webhooks/stripe` liest den Rohtext und prüft die Signatur mit `stripe.webhooks.constructEventAsync` und dem Web-Crypto-Provider. Ohne gültige Signatur: 400.
- Jede Event-ID wird in `stripe_events` eingetragen. Ist sie schon vorhanden, endet die Verarbeitung mit 200 (Stripe sendet Events mehrfach).
- `checkout.session.completed` (bzw. `async_payment_succeeded` bei SEPA): Status `paid`, `reserved` → `sold`, Tickets erzeugen, Mail-Auftrag in die Queue. Alles in einem `batch()` mit Statusbedingung `WHERE status = 'pending'`.
- Zahlung nach Ablauf der Reservierung: Wenn das Kontingent noch reicht, wird die Bestellung bestätigt, sonst automatisch erstattet und der Kunde informiert.
- `charge.refunded`: Status anpassen, Tickets ungültig machen.
- Die Erfolgsseite zeigt den Stand aus der Datenbank, nie den Rücksprung-Parametern vertrauen.

### Tickets, PDF und Mail

- Der QR-Code enthält `ticket-ID.HMAC` (Schlüssel als Secret). So erkennt der Scanner gefälschte Codes sofort, die Gültigkeit entscheidet aber immer die Datenbank.
- Der Queue-Consumer erzeugt das PDF (ein Ticket je Seite, Logo, Kategorie, Datum, QR), versendet es über Resend und wiederholt bei Fehlern. Kein PDF wird dauerhaft gespeichert, es wird bei Bedarf neu erzeugt.
- Kunden können Tickets über einen signierten Link in der Mail erneut abrufen, ohne Konto.

### Einlass

- `/scan` ist eine kleine PWA mit Kamera-Scanner (Browser-API `BarcodeDetector`, sonst eine JS-Bibliothek), hinter Cloudflare Access, Rolle `einlass`.
- Check-in ist eine einzige bedingte Anweisung: `UPDATE tickets SET checked_in_at = ?, checked_in_by = ? WHERE id = ? AND status = 'valid' AND checked_in_at IS NULL`. Genau eine geänderte Zeile = grün. Sonst rot mit Grund („bereits eingelassen um 11:04 an Gerät X“, „storniert“, „unbekannt“).
- Mehrere Geräte gleichzeitig sind dadurch sicher. Für den Fall ohne Netz: vorher WLAN/Mobilfunk in der Stadthalle testen. Ein Offline-Modus ist bewusst **nicht** Teil der ersten Version, weil er Mehrfachnutzung nicht sicher ausschließen kann.

### Storno und Erstattung

- Nur Rollen `admin`/`orga`, mit Pflicht-Begründung im Audit-Log.
- Erstattung über die Stripe-API mit Idempotency-Key, Kontingent wird freigegeben, Tickets werden ungültig.

## 6. Sicherheit und Datenschutz

- Keine Zahlungsdaten bei uns (Stripe Checkout). Gespeichert werden nur Name, E-Mail, Bestellung und Stripe-IDs.
- Datenbank in der EU-Jurisdiction. AV-Verträge mit Cloudflare, Stripe und Resend (EU-Region bei Resend prüfen) nötig. Datenschutzerklärung der Website um den Shop ergänzen.
- Aufbewahrung: Buchungsrelevante Daten nach gesetzlicher Frist (in der Regel 10 Jahre für Buchungsbelege, steuerlich prüfen lassen), Ticketnamen und Check-in-Daten nach der Veranstaltung anonymisieren (z. B. nach 3 Monaten), per Cron.
- Secrets nur über `wrangler secret put` bzw. `.dev.vars` (in `.gitignore`), nie im Repo.
- Strenge CSP, `HttpOnly`/`Secure`/`SameSite`-Cookies, CSRF-Schutz für Formulare, Rate Limiting für Checkout und Code-Eingabe (Cloudflare Rate Limiting Binding), Prüfung des Access-JWT in jeder Admin- und Scan-Anfrage (nicht nur am Rand).
- AGB, Widerrufsbelehrung (bei Freizeitveranstaltungen mit festem Termin besteht in der Regel kein Widerrufsrecht, juristisch prüfen lassen), Hinweis zum Datenschutz im Checkout.

## 7. Umgebungen

| | Entwicklung | Staging | Produktion |
| --- | --- | --- | --- |
| Ausführung | `wrangler dev` lokal | Worker `octocon-shop-staging` | Worker `octocon-shop` |
| Datenbank | lokale D1 | D1 `octocon-shop-staging` (EU) | D1 `octocon-shop` (EU) |
| Stripe | Testmodus, `stripe listen` | Testmodus | Live-Modus |
| Mail | Resend Testadresse | Resend, nur an Team | Resend |
| Zugriff | lokal | Cloudflare Access für das Team | öffentlich, Admin über Access |

Die Umgebungen sind in `shop/wrangler.jsonc` über `env.staging` und `env.production` getrennt. Testschlüssel und Liveschlüssel liegen nie in derselben Umgebung.

## 8. Meilensteine

| # | Inhalt | Ziel |
| --- | --- | --- |
| M0 | Grundgerüst `shop/`: Hono, TypeScript, Drizzle, D1-Migrationen, Vitest, CI, lokale Entwicklung dokumentiert | Anfang Januar 2027 |
| M1 | Kategorien, Preise, Verkaufszeiträume, Kontingente, Warenkorb, Rabattcodes, Stripe Checkout im Testmodus | Ende Januar 2027 |
| M2 | Webhooks mit Signaturprüfung und Idempotenz, Ticket-Erzeugung, PDF mit QR, Bestätigungsmail, Ablauf von Reservierungen | Mitte Februar 2027 |
| M3 | Admin: Dashboard (Verkäufe, Kontingente), Bestellungen suchen, Storno/Erstattung, Kategorien und Codes verwalten, Rollen, Audit-Log, CSV-Export | Mitte März 2027 |
| M4 | Einlass-PWA mit Echtzeit-Prüfung, Lasttest mit mehreren Geräten | Anfang April 2027 |
| M5 | Härtung: Security-Review, Lasttest Checkout, Rechtstexte, Datenschutz, Backups, Staging-Abnahme mit echten Testkäufen, Go-Live | **Mitte April 2027 Vorverkaufsstart** |
| M6 | Optional: Kundenkonten per Magic Link, Ticket-Umschreibung auf andere Namen, Warteliste | nach Go-Live |

Ausweichplan: Ist M5 bis Ende April 2027 nicht abgenommen, startet der Vorverkauf 2027 über einen externen Anbieter (z. B. pretix oder Ticket Tailor), und der eigene Shop geht zur nächsten Ausgabe live.

## 9. Offene Entscheidungen

1. **Datenbank:** D1 (Empfehlung) oder Supabase.
2. **Stripe-Konto:** Wer ist rechtlich Verkäufer (Verein, GbR, Firma)? Auf diesen Namen wird das Konto eröffnet. Welche Zahlarten (Karte, PayPal, Apple/Google Pay, SEPA, Klarna)?
3. **Domain:** Wie lautet die Hauptdomain, und passt `tickets.<domain>` als Adresse des Shops?
4. **Workers Paid** (ca. 5 US-$/Monat) für den Shop buchen?
5. **Verkauf:** Gewünschter Vorverkaufsstart, Kategorien (z. B. Tagesticket, Early Bird, ermäßigt, Kinder), Preise und Kontingente.
6. **Rechnungen und Umsatzsteuer:** Braucht jede Bestellung eine Rechnung, und welcher Steuersatz gilt? Mit Steuerberatung klären.
7. **Kundenkonten** schon in der ersten Version oder erst nach dem Go-Live (Empfehlung: danach, Gastbestellung reicht zum Start).
8. **Admin-Login** über Cloudflare Access (Empfehlung) und wer welche Rolle bekommt.

## 10. Quellen

- D1 Datenstandort und Jurisdiction: https://developers.cloudflare.com/d1/configuration/data-location/
- D1 Limits und Preise: https://developers.cloudflare.com/d1/platform/limits, https://developers.cloudflare.com/d1/platform/pricing/
- Workers Preise: https://developers.cloudflare.com/workers/platform/pricing/
- Stripe Webhooks: https://docs.stripe.com/webhooks
- Stripe in Workers: https://blog.cloudflare.com/announcing-stripe-support-in-workers, https://hono.dev/examples/stripe-webhook
