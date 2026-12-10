// Fungsi bersama untuk halaman admin dan pembeli
const $ = id => document.getElementById(id);
const rp = n => "Rp " + Number(n || 0).toLocaleString("id-ID");
const dt = s => s ? new Date(s).toLocaleDateString("id-ID", { day: "2-digit", month: "short", year: "numeric" }) : "-";
const esc = s => String(s ?? "").replace(/[&<>"']/g, c => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
const dayDiff = (a, b) => Math.round((new Date(a) - new Date(b)) / 86400000);
const toInput = d => { const x = new Date(d); return x.getFullYear() + "-" + String(x.getMonth() + 1).padStart(2, "0") + "-" + String(x.getDate()).padStart(2, "0"); };
const modal = id => bootstrap.Modal.getOrCreateInstance($(id));
const statusPill = s => `<span class="pill ${s === "Active" ? "info" : s === "Completed" ? "ok" : "gray"}">${esc(s)}</span>`;
const devPill = s => `<span class="pill ${s === "Available" ? "ok" : s === "Rented" ? "info" : "warn"}">${esc(s)}</span>`;

const kycLabels = { Unverified: "Belum Upload", Pending: "Menunggu", Verified: "Terverifikasi", Rejected: "Ditolak" };
const kycPill = s => `<span class="pill ${s === "Verified" ? "ok" : s === "Rejected" ? "bad" : "warn"}">${esc(kycLabels[s] || s)}</span>`;

function phoneColor(n) {
    n = String(n || "").toLowerCase();
    const map = [["titanium", "#b9b3a8"], ["midnight", "#1f2937"], ["black", "#1c1c1e"], ["blue", "#7aa7d9"], ["pink", "#f3b5c8"],
    ["white", "#eceff4"], ["gold", "#e6c98f"], ["red", "#d33a3a"], ["green", "#7fb88f"], ["purple", "#b7a3dc"], ["starlight", "#e9e4da"], ["yellow", "#f1d86b"]];
    for (const [k, v] of map) if (n.includes(k)) return v;
    return "#94a3b8";
}
// Foto barang jika ada, kalau belum ada pakai ilustrasi sesuai warna
const devVisual = d => `<div class="dev-visual" style="--c:${phoneColor(d.color)}">${devPill(d.status)}${d.imageUrl
    ? `<img class="dev-photo" src="${esc(d.imageUrl)}" alt="${esc(d.model)}">` : `<div class="phone"></div>`}</div>`;

function toast(msg, type = "success") {
    const el = document.createElement("div");
    el.className = "toast-x " + (type === "success" ? "" : "danger");
    el.innerHTML = `<i class="bi ${type === "success" ? "bi-check-circle-fill" : "bi-exclamation-triangle-fill"}"></i><span>${esc(msg)}</span>`;
    $("toasts").appendChild(el);
    setTimeout(() => el.classList.add("show"), 10);
    setTimeout(() => { el.classList.remove("show"); setTimeout(() => el.remove(), 350); }, 3800);
}

async function api(method, url, body) {
    const form = body instanceof FormData;
    const res = await fetch(url, {
        method,
        headers: form ? {} : { "Content-Type": "application/json" },
        body: form ? body : body ? JSON.stringify(body) : undefined
    });
    if (res.status === 401) { location.href = "/Account/Login"; throw new Error("Sesi berakhir"); }
    const text = await res.text();
    if (!res.ok) {
        let m = text;
        try { const j = JSON.parse(text); m = j.message || j.title || (typeof j === "string" ? j : text); } catch { }
        throw new Error(m || ("HTTP " + res.status));
    }
    return text ? JSON.parse(text) : null;
}

// Pratinjau file gambar sebelum diupload
function preview(input, imgId) {
    const f = input.files[0], img = $(imgId);
    if (f && f.size > 5 * 1024 * 1024) { input.value = ""; img.classList.add("d-none"); return toast("Ukuran gambar maksimal 5 MB", "danger"); }
    img.classList.toggle("d-none", !f);
    if (f) img.src = URL.createObjectURL(f);
}
