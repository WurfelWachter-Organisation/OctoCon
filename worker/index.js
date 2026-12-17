// Die Website besteht nur aus statischen Dateien (dist/), die Cloudflare direkt ausliefert.
// Dieser Worker läuft nur für Anfragen, zu denen es keine Datei gibt, und reicht sie an
// die Assets weiter (dort greift die 404-Seite).
export default {
  async fetch(request, env) {
    return env.ASSETS.fetch(request);
  },
};
