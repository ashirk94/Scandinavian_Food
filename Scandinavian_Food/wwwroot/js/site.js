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
        const current = () => root.dataset.theme || (systemDark.matches ? "dark" : "light");
        const label = () => {
            const next = current() === "dark" ? "light" : "dark";
            themeToggle.setAttribute("aria-label", `Switch to ${next} mode`);
            themeToggle.title = `Switch to ${next} mode`;
        };
        themeToggle.addEventListener("click", () => {
            const next = current() === "dark" ? "light" : "dark";
            root.dataset.theme = next;
            try { localStorage.setItem("theme", next); } catch { }
            label();
        });
        systemDark.addEventListener("change", label);
        label();
    }

    // Show <time datetime="...Z"> values in the reader's own time zone, relative when recent.
    const relative = new Intl.RelativeTimeFormat(undefined, { numeric: "auto" });
    const absolute = new Intl.DateTimeFormat(undefined, { dateStyle: "medium" });
    const full = new Intl.DateTimeFormat(undefined, { dateStyle: "full", timeStyle: "short" });
    const units = [["year", 31536000], ["month", 2592000], ["week", 604800], ["day", 86400], ["hour", 3600], ["minute", 60]];
    document.querySelectorAll("time[datetime]").forEach((el) => {
        const date = new Date(el.getAttribute("datetime"));
        if (Number.isNaN(date.getTime())) return;
        const seconds = (date.getTime() - Date.now()) / 1000;
        el.title = full.format(date);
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
