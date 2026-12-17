#!/usr/bin/env bash
# Erzeugt die Website als statisches HTML in ./dist (für Cloudflare Workers Static Assets).
# Läuft automatisch bei "npx wrangler deploy" (siehe wrangler.jsonc, build.command)
# und lokal in Git Bash, macOS oder Linux.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"

OUT="$ROOT/dist"
WORK="$ROOT/.build"
PUBLISH="$WORK/publish"
PORT="${STATIC_PORT:-5099}"
BASE="http://127.0.0.1:$PORT"

# Seiten, die als HTML erzeugt werden: "<Route> <Datei>"
PAGES=(
  "/ index.html"
  "/ticketshop ticketshop.html"
  "/faq faq.html"
  "/impressum impressum.html"
  "/datenschutz datenschutz.html"
  "/404 404.html"
)

export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_NOLOGO=1
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
# Fehlt unter Linux die ICU-Bibliothek, im Invariant-Modus laufen. Die Seite nutzt keine
# kulturabhängigen Formate, und die Zeitzone kommt unter Linux aus tzdata.
if [ "$(uname -s)" = "Linux" ] && ! ls /usr/lib*/libicuuc.so* /usr/lib/*/libicuuc.so* >/dev/null 2>&1; then
  export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1
fi

# .NET 10 SDK bereitstellen (im Cloudflare-Build ist keins vorinstalliert)
dotnet_major() { "$1" --version 2>/dev/null | cut -d. -f1; }
DOTNET="dotnet"
if ! command -v dotnet >/dev/null 2>&1 || [ "$(dotnet_major dotnet)" -lt 10 ] 2>/dev/null; then
  DOTNET_DIR="${DOTNET_INSTALL_DIR:-$HOME/.dotnet}"
  if [ ! -x "$DOTNET_DIR/dotnet" ] || [ "$(dotnet_major "$DOTNET_DIR/dotnet")" != "10" ]; then
    echo "==> Installiere .NET 10 SDK nach $DOTNET_DIR"
    curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$WORK-dotnet-install.sh"
    bash "$WORK-dotnet-install.sh" --channel 10.0 --install-dir "$DOTNET_DIR" --no-path
    rm -f "$WORK-dotnet-install.sh"
  fi
  DOTNET="$DOTNET_DIR/dotnet"
  export DOTNET_ROOT="$DOTNET_DIR"
fi
echo "==> .NET SDK $("$DOTNET" --version)"

echo "==> Veröffentliche App"
rm -rf "$WORK" "$OUT"
mkdir -p "$WORK" "$OUT"
"$DOTNET" publish OctoCon.Web.csproj -c Release -o "$PUBLISH" -p:UseAppHost=false

echo "==> Starte App auf $BASE"
(
  cd "$PUBLISH"
  ASPNETCORE_URLS="$BASE" ASPNETCORE_ENVIRONMENT=Production \
    exec "$DOTNET" OctoCon.Web.dll
) > "$WORK/server.log" 2>&1 &
SERVER_PID=$!
stop_server() { kill "$SERVER_PID" 2>/dev/null || true; }
trap stop_server EXIT

for _ in $(seq 1 60); do
  curl -fs -o /dev/null "$BASE/" && break
  sleep 1
done
curl -fs -o /dev/null "$BASE/" || { echo "App startet nicht:"; cat "$WORK/server.log"; exit 1; }

echo "==> Kopiere statische Dateien"
(cd "$PUBLISH/wwwroot" && find . -type f ! -name '*.gz' ! -name '*.br' | while read -r f; do
  mkdir -p "$OUT/$(dirname "$f")"
  cp "$f" "$OUT/$f"
done)

echo "==> Rendere Seiten"
for entry in "${PAGES[@]}"; do
  route="${entry%% *}"
  file="${entry##* }"
  echo "    $route -> $file"
  if [ "$route" = "/404" ]; then
    curl -sS "$BASE$route" -o "$OUT/$file"
  else
    curl -fsS "$BASE$route" -o "$OUT/$file"
  fi
done

# Verweise auf Dateien, die nur die App ausliefert (z. B. Assets mit Fingerprint),
# nachladen, damit jeder lokale Link im HTML auch in dist existiert.
echo "==> Prüfe lokale Verweise"
missing=0
for url in $(grep -ohE '(href|src|poster|content)="/[^"/][^"]*"' "$OUT"/*.html | sed -E 's/^[a-z]+="//; s/"$//; s/[?#].*$//' | sort -u); do
  case "$url" in
    /|/ticketshop|/faq|/impressum|/datenschutz|/startseite|/404) continue ;;
  esac
  [ -f "$OUT$url" ] && continue
  mkdir -p "$OUT$(dirname "$url")"
  if curl -fs "$BASE$url" -o "$OUT$url"; then
    echo "    nachgeladen: $url"
  else
    echo "    FEHLT: $url"; missing=1
  fi
done
[ "$missing" -eq 0 ] || { echo "Es fehlen verlinkte Dateien."; exit 1; }

# /startseite war eine Route der App: weiterleiten
cat > "$OUT/_redirects" <<'REDIRECTS'
/startseite / 301
/Home/Index / 301
REDIRECTS

# Sicherheits-Header wie in Program.cs (die App läuft auf Cloudflare nicht mit)
cat > "$OUT/_headers" <<'HEADERS'
/*
  X-Content-Type-Options: nosniff
  Referrer-Policy: strict-origin-when-cross-origin
  X-Frame-Options: DENY
  Permissions-Policy: camera=(), microphone=(), geolocation=()
  Strict-Transport-Security: max-age=31536000
  Content-Security-Policy: default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; font-src 'self'; img-src 'self' data:; connect-src 'self'; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'

/fonts/*
  Cache-Control: public, max-age=31536000, immutable
HEADERS

echo "==> Fertig: $(find "$OUT" -type f | wc -l) Dateien in dist/"
