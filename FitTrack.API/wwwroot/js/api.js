// Zajednički sloj za komunikaciju sa FitTrack API-jem.
// JWT token se čuva u localStorage

const API_BASE = ""; //API i frontend se serviraju sa istog Kestrel servera

function getToken() {
  return localStorage.getItem("fittrack_token");  
}

function setSession(authResponse) {
  localStorage.setItem("fittrack_token", authResponse.token);
  localStorage.setItem("fittrack_user", JSON.stringify({
    ime: authResponse.ime,
    prezime: authResponse.prezime,
    email: authResponse.email,
    uloge: authResponse.uloge
  }));
}

function getUser() {
  const raw = localStorage.getItem("fittrack_user");
  return raw ? JSON.parse(raw) : null;
}

function isAdmin() {
  const u = getUser();
  return !!u && u.uloge.includes("Administrator");
}

function logout() {
  localStorage.removeItem("fittrack_token");
  localStorage.removeItem("fittrack_user");
  window.location.href = "index.html";
}

function requireAuth() {
  if (!getToken()) {
    window.location.href = "index.html";
  }
}

function requireAdmin() {
  requireAuth();
  if (!isAdmin()) {
    window.location.href = "raspored.html";
  }
}

function pocetnaStranica() {
  return isAdmin() ? "admin.html" : "raspored.html";
}


async function api(path, options = {}) {
  const headers = { "Content-Type": "application/json", ...(options.headers || {}) };
  const token = getToken();
  if (token) headers["Authorization"] = `Bearer ${token}`;

  const response = await fetch(API_BASE + path, { ...options, headers });

  if (response.status === 204) return null;

  let body = null;
  try { body = await response.json(); } catch { /* prazno telo */ }

  if (!response.ok) {
    const poruka = body?.poruka || `Greška ${response.status}`;
    const greske = body?.greske ? body.greske.join(" ") : "";
    throw new Error(greske ? `${poruka} ${greske}` : poruka);
  }

  return body;
}

function renderNav(activePage) {
  const user = getUser();
  const el = document.getElementById("nav-links");
  if (!el) return;

  if (!user) {
    el.innerHTML = `<a href="index.html">Prijava</a>`;
    return;
  }

  const links = isAdmin()
    ? [{ href: "admin.html", label: "Administracija" }]
    : [
        { href: "raspored.html", label: "Raspored" },
        { href: "moje.html", label: "Moj nalog" }
      ];

  el.innerHTML = links
    .map(l => `<a href="${l.href}" class="${activePage === l.href ? "active" : ""}">${l.label}</a>`)
    .join("") + `<button id="logout-btn">Odjava (${user.ime})</button>`;

  document.getElementById("logout-btn").addEventListener("click", logout);
}

function formatDatum(iso) {
  const d = new Date(iso);
  return d.toLocaleString("sr-RS", { day: "2-digit", month: "2-digit", year: "numeric", hour: "2-digit", minute: "2-digit" });
}

function pillClass(status) {
  return "pill pill-" + String(status).toLowerCase();
}
