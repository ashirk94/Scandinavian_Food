// Scandinavian Food — small progressive enhancements. The site works without JavaScript.
(() => {
    "use strict";

    // Mobile navigation toggle.
    const toggle = document.querySelector("[data-nav-toggle]");
    const menu = document.getElementById("nav-menu");
    if (toggle && menu) {
        toggle.addEventListener("click", () => {
            const open = menu.classList.toggle("is-open");
            toggle.setAttribute("aria-expanded", String(open));
        });
    }

    // Light/dark toggle. Without a saved choice the site follows the system setting.
    const themeToggle = document.querySelector("[data-theme-toggle]");
    if (themeToggle) {
        const root = document.documentElement;
        const systemDark = window.matchMedia("(prefers-color-scheme: dark)");
        const current = () => root.dataset.theme === "dark" ? "dark" : "light";
        const saved = () => { try { return localStorage.getItem("theme"); } catch { return null; } };

        // Dark Reader marks the page when it is recolouring it.
        const darkReaderActive = () => root.hasAttribute("data-darkreader-mode") || !!document.querySelector("style.darkreader");

        // Keep the Dark Reader lock in step with the theme: locked in dark mode, free in light mode.
        const syncDarkReaderLock = () => {
            let lock = document.querySelector('meta[name="darkreader-lock"]');
            if (current() === "dark" && !lock) {
                lock = document.createElement("meta");
                lock.name = "darkreader-lock";
                document.head.appendChild(lock);
            } else if (current() === "light" && lock) {
                lock.remove();
            }
        };
        const label = () => {
            const next = current() === "dark" ? "light" : "dark";
            themeToggle.setAttribute("aria-label", `Switch to ${next} mode`);
            themeToggle.title = `Switch to ${next} mode`;
        };
        themeToggle.addEventListener("click", () => {
            const next = current() === "dark" ? "light" : "dark";
            const recoloured = darkReaderActive();
            root.dataset.theme = next;
            try { localStorage.setItem("theme", next); } catch { }
            syncDarkReaderLock();
            label();
            // Dark Reader only reads the lock when a page loads, so reload once to hand dark mode
            // over to the site's own theme instead of recolouring it twice.
            if (next === "dark" && recoloured) location.reload();
        });
        // Without a saved choice, follow the system setting when it changes.
        systemDark.addEventListener("change", () => {
            if (saved() !== "light" && saved() !== "dark") {
                root.dataset.theme = systemDark.matches ? "dark" : "light";
                syncDarkReaderLock();
                label();
            }
        });
        label();

        // Dark Reader darkens the light theme by keeping its warm cream hue, which turns brown.
        // If a visitor is using Dark Reader and hasn't picked a theme, switch to the site's own
        // dark theme instead (and lock Dark Reader out). The choice is saved first, so this
        // reloads at most once; without storage it doesn't reload at all.
        if (darkReaderActive() && current() === "light" && saved() === null) {
            try {
                localStorage.setItem("theme", "dark");
                if (saved() === "dark") location.reload();
            } catch { }
        }
    }

    // Show <time datetime="...Z"> values in the reader's own time zone, relative when recent.
    const relative = new Intl.RelativeTimeFormat(undefined, { numeric: "auto" });
    const absolute = new Intl.DateTimeFormat(undefined, { dateStyle: "medium" });
    const full = new Intl.DateTimeFormat(undefined, { dateStyle: "full", timeStyle: "short" });
    const monthYear = new Intl.DateTimeFormat(undefined, { month: "long", year: "numeric" });
    const units = [["year", 31536000], ["month", 2592000], ["week", 604800], ["day", 86400], ["hour", 3600], ["minute", 60]];
    document.querySelectorAll("time[datetime]").forEach((el) => {
        const date = new Date(el.getAttribute("datetime"));
        if (Number.isNaN(date.getTime())) return;
        const seconds = (date.getTime() - Date.now()) / 1000;
        el.title = full.format(date);
        if (el.hasAttribute("data-absolute")) { el.textContent = monthYear.format(date); return; }
        if (Math.abs(seconds) > 2592000) { el.textContent = absolute.format(date); return; }
        if (Math.abs(seconds) < 60) { el.textContent = "just now"; return; }
        const [unit, size] = units.find(([, s]) => Math.abs(seconds) >= s);
        el.textContent = relative.format(Math.round(seconds / size), unit);
    });

    // Live character counters for textareas with data-max.
    document.querySelectorAll("[data-count-for]").forEach((counter) => {
        const field = document.getElementById(counter.dataset.countFor);
        const max = Number(counter.dataset.max);
        if (!field || !max) return;
        const update = () => {
            const length = field.value.length;
            counter.textContent = `${length} / ${max}`;
            counter.classList.toggle("is-over", length > max);
        };
        field.addEventListener("input", update);
        update();
    });

    // Quiz progress bar.
    const quiz = document.querySelector("[data-quiz]");
    if (quiz) {
        const total = Number(quiz.dataset.total);
        const bar = document.querySelector("[data-progress-bar]");
        const label = document.querySelector("[data-progress-label]");
        const update = () => {
            const answered = new Set([...quiz.querySelectorAll("input[type=radio]:checked")].map((i) => i.name)).size;
            if (bar) bar.style.width = `${(answered / total) * 100}%`;
            if (label) label.textContent = `${answered} of ${total} answered`;
        };
        quiz.addEventListener("change", update);
        update();
    }

    // Demo mode: one-click fill of the login form.
    document.querySelectorAll("[data-demo-login]").forEach((button) => {
        button.addEventListener("click", () => {
            const form = button.closest("form") || document.querySelector("form[data-login]");
            if (!form) return;
            form.querySelector("[name=Username]").value = button.dataset.user;
            form.querySelector("[name=Password]").value = button.dataset.password;
            form.requestSubmit();
        });
    });
})();
