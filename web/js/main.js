/* =========================================================
   Taekwondo Interactivo · Interacciones del sitio
   Sin librerías externas.
   ========================================================= */
(function () {
  "use strict";

  var reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

  /* ---------- Cabecera, progreso y menú ---------- */
  var header = document.querySelector(".site-header");
  var progressBar = document.getElementById("progressBar");
  var nav = document.getElementById("nav");
  var menuBtn = document.getElementById("menuBtn");

  function onScroll() {
    var y = window.scrollY || document.documentElement.scrollTop;
    if (header) header.classList.toggle("is-scrolled", y > 12);

    if (progressBar) {
      var max = document.documentElement.scrollHeight - window.innerHeight;
      var pct = max > 0 ? (y / max) * 100 : 0;
      progressBar.style.width = Math.min(100, Math.max(0, pct)) + "%";
    }
  }
  window.addEventListener("scroll", onScroll, { passive: true });
  window.addEventListener("resize", onScroll);
  onScroll();

  function closeMenu() {
    if (!nav || !menuBtn) return;
    nav.classList.remove("is-open");
    menuBtn.setAttribute("aria-expanded", "false");
    menuBtn.setAttribute("aria-label", "Abrir menú");
  }

  if (menuBtn && nav) {
    menuBtn.addEventListener("click", function () {
      var open = menuBtn.getAttribute("aria-expanded") === "true";
      if (open) {
        closeMenu();
      } else {
        nav.classList.add("is-open");
        menuBtn.setAttribute("aria-expanded", "true");
        menuBtn.setAttribute("aria-label", "Cerrar menú");
      }
    });

    nav.addEventListener("click", function (e) {
      if (e.target.closest("a")) closeMenu();
    });

    document.addEventListener("keydown", function (e) {
      if (e.key === "Escape") closeMenu();
    });

    window.addEventListener("resize", function () {
      if (window.innerWidth > 1200) closeMenu();
    });
  }

  /* ---------- Aparición al hacer scroll ---------- */
  var revealItems = Array.prototype.slice.call(document.querySelectorAll(".reveal"));

  if (reduceMotion || !("IntersectionObserver" in window)) {
    revealItems.forEach(function (el) { el.classList.add("is-in"); });
  } else {
    var revealObserver = new IntersectionObserver(function (entries) {
      entries.forEach(function (entry) {
        if (!entry.isIntersecting) return;
        var el = entry.target;
        var siblings = Array.prototype.slice.call(
          el.parentElement ? el.parentElement.children : []
        ).filter(function (n) { return n.classList && n.classList.contains("reveal"); });
        var index = siblings.indexOf(el);
        var delay = index > -1 ? Math.min(index, 5) * 65 : 0;
        el.style.transitionDelay = delay + "ms";
        el.classList.add("is-in");
        revealObserver.unobserve(el);
      });
    }, { threshold: 0.12, rootMargin: "0px 0px -8% 0px" });

    revealItems.forEach(function (el) { revealObserver.observe(el); });
  }

  /* ---------- Navegación activa ---------- */
  var navLinks = Array.prototype.slice.call(document.querySelectorAll(".nav a[href^='#']"));
  var sections = navLinks
    .map(function (link) { return document.querySelector(link.getAttribute("href")); })
    .filter(Boolean);

  if ("IntersectionObserver" in window && sections.length) {
    var sectionObserver = new IntersectionObserver(function (entries) {
      entries.forEach(function (entry) {
        if (!entry.isIntersecting) return;
        navLinks.forEach(function (link) {
          var active = link.getAttribute("href") === "#" + entry.target.id;
          link.classList.toggle("is-active", active);
          if (active) link.setAttribute("aria-current", "true");
          else link.removeAttribute("aria-current");
        });
      });
    }, { rootMargin: "-45% 0px -50% 0px", threshold: 0 });

    sections.forEach(function (s) { sectionObserver.observe(s); });
  }

  /* ---------- Filtros de la galería ---------- */
  var filterButtons = Array.prototype.slice.call(document.querySelectorAll(".gallery-filters button"));
  var shots = Array.prototype.slice.call(document.querySelectorAll("#gallery .shot"));
  var lightbox = document.getElementById("lightbox");

  function currentShots() {
    return shots.filter(function (s) { return !s.classList.contains("is-hidden"); });
  }

  filterButtons.forEach(function (btn) {
    btn.addEventListener("click", function () {
      var filter = btn.getAttribute("data-filter");
      filterButtons.forEach(function (b) {
        b.setAttribute("aria-pressed", String(b === btn));
      });
      shots.forEach(function (shot) {
        var show = filter === "all" || shot.getAttribute("data-cat") === filter;
        shot.classList.toggle("is-hidden", !show);
      });
      if (lightbox && lightbox.open) lightbox.close();
    });
  });

  /* ---------- Visor de imágenes ---------- */
  if (lightbox && typeof lightbox.showModal === "function") {
    var lbImg = document.getElementById("lbImg");
    var lbCap = document.getElementById("lbCap");
    var lbCount = document.getElementById("lbCount");
    var btnClose = lightbox.querySelector(".lb-close");
    var btnPrev = lightbox.querySelector(".lb-prev");
    var btnNext = lightbox.querySelector(".lb-next");
    var visible = [];
    var index = 0;
    var lastFocused = null;

    function render() {
      var shot = visible[index];
      if (!shot) return;
      var trigger = shot.querySelector(".shot-btn");
      var img = shot.querySelector("img");
      lbImg.src = trigger.getAttribute("data-full");
      lbImg.alt = img ? img.alt : "";
      lbCap.textContent = trigger.getAttribute("data-caption") || "";
      lbCount.textContent = index + 1 + " / " + visible.length;
    }

    function openAt(shot) {
      visible = currentShots();
      index = Math.max(0, visible.indexOf(shot));
      lastFocused = document.activeElement;
      render();
      lightbox.showModal();
      if (btnClose) btnClose.focus();
    }

    function step(dir) {
      if (!visible.length) return;
      index = (index + dir + visible.length) % visible.length;
      render();
    }

    shots.forEach(function (shot) {
      var trigger = shot.querySelector(".shot-btn");
      if (!trigger) return;
      trigger.addEventListener("click", function () { openAt(shot); });
    });

    if (btnClose) btnClose.addEventListener("click", function () { lightbox.close(); });
    if (btnPrev) btnPrev.addEventListener("click", function () { step(-1); });
    if (btnNext) btnNext.addEventListener("click", function () { step(1); });

    lightbox.addEventListener("click", function (e) {
      if (e.target === lightbox) lightbox.close();
    });

    lightbox.addEventListener("keydown", function (e) {
      if (e.key === "ArrowLeft") { e.preventDefault(); step(-1); }
      if (e.key === "ArrowRight") { e.preventDefault(); step(1); }
    });

    lightbox.addEventListener("close", function () {
      lbImg.src = "";
      if (lastFocused && typeof lastFocused.focus === "function") lastFocused.focus();
    });
  }

  /* ---------- Año del pie (opcional) ---------- */
  var yearEls = document.querySelectorAll("[data-year]");
  yearEls.forEach(function (el) { el.textContent = new Date().getFullYear(); });
})();
