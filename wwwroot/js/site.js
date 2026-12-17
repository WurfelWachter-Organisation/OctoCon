// FAQ-Akkordeon
document.addEventListener("DOMContentLoaded", function () {
  var questions = document.querySelectorAll(".faq-question");

  questions.forEach(function (btn) {
    btn.addEventListener("click", function () {
      var expanded = btn.getAttribute("aria-expanded") === "true";
      var answer = document.getElementById(btn.getAttribute("aria-controls"));

      btn.setAttribute("aria-expanded", String(!expanded));
      if (answer) {
        answer.classList.toggle("open", !expanded);
      }
    });
  });
});

// Sticky-Navbar: Glass-Effekt verstärken sobald gescrollt wird
document.addEventListener("DOMContentLoaded", function () {
  var header = document.querySelector(".site-header");
  if (!header) return;

  var ticking = false;

  function updateHeader() {
    header.classList.toggle("is-scrolled", window.scrollY > 12);
    ticking = false;
  }

  document.addEventListener(
    "scroll",
    function () {
      if (!ticking) {
        window.requestAnimationFrame(updateHeader);
        ticking = true;
      }
    },
    { passive: true }
  );

  updateHeader();
});

// Scroll-Reveal: Sektionen faden beim Scrollen ins Bild ein
document.addEventListener("DOMContentLoaded", function () {
  var targets = document.querySelectorAll(".reveal");
  if (!targets.length) return;

  if (!("IntersectionObserver" in window)) {
    targets.forEach(function (el) {
      el.classList.add("in-view");
    });
    return;
  }

  var observer = new IntersectionObserver(
    function (entries) {
      entries.forEach(function (entry) {
        if (entry.isIntersecting) {
          entry.target.classList.add("in-view");
          observer.unobserve(entry.target);
        }
      });
    },
    { threshold: 0.12, rootMargin: "0px 0px -60px 0px" }
  );

  targets.forEach(function (el) {
    observer.observe(el);
  });
});

// Hero-Video: bei "Bewegung reduzieren" anhalten (Poster bleibt sichtbar)
document.addEventListener("DOMContentLoaded", function () {
  var video = document.querySelector(".hero-video");
  if (!video || !window.matchMedia) return;

  var reduce = window.matchMedia("(prefers-reduced-motion: reduce)");

  function apply() {
    if (reduce.matches) {
      video.pause();
      video.removeAttribute("autoplay");
    } else {
      var p = video.play();
      if (p && p.catch) p.catch(function () {});
    }
  }

  apply();
  if (reduce.addEventListener) reduce.addEventListener("change", apply);
});

// Galerie-Lightbox mit nativem <dialog>; ohne JS öffnen die Links das Foto direkt
document.addEventListener("DOMContentLoaded", function () {
  var grid = document.querySelector("[data-gallery]");
  var dialog = document.querySelector(".lightbox");
  if (!grid || !dialog || typeof dialog.showModal !== "function") return;

  var items = Array.prototype.slice.call(grid.querySelectorAll(".gallery-item"));
  var img = dialog.querySelector("img");
  var caption = dialog.querySelector("figcaption");
  var current = 0;

  function show(index) {
    current = (index + items.length) % items.length;
    var item = items[current];
    var thumb = item.querySelector("img");
    img.src = item.getAttribute("href");
    img.alt = thumb ? thumb.alt : "";
    caption.textContent = item.getAttribute("data-caption") || "";
  }

  items.forEach(function (item, index) {
    item.addEventListener("click", function (e) {
      e.preventDefault();
      show(index);
      dialog.showModal();
    });
  });

  dialog.querySelector(".lightbox-close").addEventListener("click", function () {
    dialog.close();
  });
  dialog.querySelector(".lightbox-prev").addEventListener("click", function () {
    show(current - 1);
  });
  dialog.querySelector(".lightbox-next").addEventListener("click", function () {
    show(current + 1);
  });

  // Klick auf den abgedunkelten Hintergrund schließt
  dialog.addEventListener("click", function (e) {
    if (e.target === dialog) dialog.close();
  });

  dialog.addEventListener("keydown", function (e) {
    if (e.key === "ArrowLeft") show(current - 1);
    if (e.key === "ArrowRight") show(current + 1);
  });

  dialog.addEventListener("close", function () {
    if (items[current]) items[current].focus();
  });
});
