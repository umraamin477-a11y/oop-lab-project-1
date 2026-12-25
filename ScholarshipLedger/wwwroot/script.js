// ===== Module 5: Donation & Transparent Ledger (frontend, talks to the C# API) =====

let pools = [];      // from server
let ledger = [];     // from server
let stats = { totalRaised: 0, totalReleased: 0, totalBalance: 0, totalDonors: 0 };
let topDonors = [];
let filter = "ALL";
let broken = -1;     // first invalid block (-1 = all valid)

const $ = id => document.getElementById(id);
const money = n => "Rs. " + Number(n).toLocaleString();
const esc = s => String(s).replace(/[&<>"']/g, c => ({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;"}[c]));

// ---------- API helper ----------
async function api(path, method = "GET", body) {
  const res = await fetch("/api/" + path, {
    method,
    headers: body ? { "Content-Type": "application/json" } : undefined,
    body: body ? JSON.stringify(body) : undefined
  });
  const data = res.status === 204 ? {} : await res.json().catch(() => ({}));
  if (!res.ok) throw new Error(data.error || data.title || "Server error");
  return data;
}

async function refresh() {
  const s = await api("state");
  pools = s.pools; ledger = s.ledger; stats = s.stats; topDonors = s.topDonors;
  render();
}

// ---------- DONATE ----------
async function donate() {
  const who = $("donorName").value.trim();
  const amount = Number($("donateAmount").value);
  if (who === "" || !Number.isInteger(amount) || amount <= 0) return toast("Enter donor name and a valid amount.", false);
  try {
    await api("donate", "POST", { donor: who, poolId: Number($("donatePool").value), amount });
    broken = -1; $("verifyMsg").textContent = "";
    await refresh();
    toast("Thank you " + who + "! " + money(amount) + " donated.", true);
    $("donorName").value = ""; $("donateAmount").value = "";
  } catch (e) { toast(e.message, false); }
}

// ---------- RELEASE FUNDS ----------
async function releaseFunds() {
  const who = $("studentName").value.trim();
  const sem = $("semester").value;
  const amount = Number($("releaseAmount").value);
  if (who === "" || !Number.isInteger(amount) || amount <= 0) return toast("Enter student name and a valid amount.", false);
  try {
    await api("release", "POST", { student: who, poolId: Number($("releasePool").value), semester: sem, amount });
    broken = -1; $("verifyMsg").textContent = "";
    await refresh();
    toast(money(amount) + " released to " + who + " (" + sem + ").", true);
    $("studentName").value = ""; $("releaseAmount").value = "";
  } catch (e) { toast(e.message, false); }
}

// ---------- VERIFY / TAMPER ----------
function showVerify(r) {
  broken = r.brokenAt;
  const m = $("verifyMsg");
  m.textContent = r.message;
  m.className = "msg " + (r.valid ? "ok" : "err");
  toast(r.valid ? "Ledger verified" : "Tampering detected!", r.valid);
}
async function verifyLedger() {
  try { const r = await api("verify"); await refresh(); showVerify(r); render(); }
  catch (e) { toast(e.message, false); }
}
async function tamperDemo() {
  try { const r = await api("tamper", "POST"); await refresh(); showVerify(r); render(); }
  catch (e) { toast(e.message, false); }
}

// ---------- SHOW ON PAGE ----------
function toast(text, ok) {
  const t = document.createElement("div");
  t.className = "toast " + (ok ? "ok" : "err");
  t.textContent = text;
  $("toasts").appendChild(t);
  setTimeout(() => t.classList.add("out"), 2800);
  setTimeout(() => t.remove(), 3200);
}

function countUp(el, to) {
  const from = Number(el.dataset.v || 0), t0 = performance.now();
  el.dataset.v = to;
  (function step(t) {
    const k = Math.min((t - t0) / 700, 1);
    el.textContent = Math.round(from + (to - from) * k).toLocaleString();
    if (k < 1) requestAnimationFrame(step);
  })(t0);
}

function render() {
  // dropdowns (value = pool id from the database)
  const opts = pools.map(p => `<option value="${p.id}">${esc(p.name)}</option>`).join("");
  ["donatePool", "releasePool"].forEach(id => { const s = $(id), v = s.value; s.innerHTML = opts; if (v) s.value = v; });

  // stats
  countUp($("totalRaised"), stats.totalRaised);
  countUp($("totalReleased"), stats.totalReleased);
  countUp($("totalBalance"), stats.totalBalance);
  countUp($("totalDonors"), stats.totalDonors);

  // pool summary table
  $("poolTable").innerHTML = pools.map((p, i) => `<tr data-i="${p.id}" style="animation-delay:${i * 0.03}s">
    <td>${esc(p.name)}</td><td>${money(p.raised)}</td><td>${money(p.goal)}</td>
    <td>${money(p.released)}</td><td><b>${money(p.balance)}</b></td>
    <td><div class="bar"><div class="bar-fill" data-w="${Math.min(100, Math.round(p.raised / p.goal * 100))}"></div></div></td></tr>`).join("");

  // release history table
  const rel = ledger.filter(b => b.type === "RELEASE").reverse();
  $("releaseTable").innerHTML = rel.length === 0 ? '<tr><td colspan="6" class="empty">No releases yet.</td></tr>' :
    rel.map((b, i) => `<tr style="animation-delay:${i * 0.05}s"><td>${b.index}</td><td>${esc(b.who)}</td>
      <td>${esc(b.pool)}</td><td>${esc(b.semester)}</td><td><b>${money(b.amount)}</b></td><td>${esc(b.time)}</td></tr>`).join("");

  requestAnimationFrame(() => requestAnimationFrame(() =>
    document.querySelectorAll(".bar-fill").forEach(f => f.style.width = f.dataset.w + "%")));

  // top donors
  $("board").innerHTML = topDonors.length === 0 ? '<p class="empty">No donations yet.</p>' :
    topDonors.map((d, i) => `<div class="row" style="animation-delay:${i * 0.08}s">
      <span class="medal">${i + 1}</span><span>${esc(d.name)}</span>
      <div class="bar"><div class="bar-fill" data-w="${Math.round(d.total / topDonors[0].total * 100)}"></div></div>
      <span class="amt">${money(d.total)}</span></div>`).join("");
  requestAnimationFrame(() => requestAnimationFrame(() =>
    document.querySelectorAll(".bar-fill").forEach(f => f.style.width = f.dataset.w + "%")));

  // ledger (filtered)
  $("ledger").innerHTML = ledger.filter(b => filter === "ALL" || b.type === filter)
    .map(b => {
      const bad = broken !== -1 && b.index >= broken;
      const status = broken === -1 ? "" : (bad ? "Invalid" : "Valid");
      return `<div class="block ${bad ? "broken" : ""}">
        <span class="status">${status}</span>
        <b>Block ${b.index}</b><span class="badge ${b.type}">${b.type}</span>${esc(b.time)}<br>
        Pool: ${esc(b.pool)} | By/To: ${esc(b.who)} | Semester: ${esc(b.semester)} | Amount: ${money(b.amount)}
        <code title="${b.prevHash}">Prev: ${b.prevHash.slice(0, 24)}…</code><code title="${b.hash}">Hash: ${b.hash.slice(0, 24)}…</code></div>`;
    }).join("");
}

// ---------- EVENTS ----------
$("donateBtn").onclick = donate;
$("releaseBtn").onclick = releaseFunds;
$("verifyBtn").onclick = verifyLedger;
$("tamperBtn").onclick = tamperDemo;
$("exportBtn").onclick = () => { window.location.href = "/api/export"; toast("Ledger exported as CSV.", true); };
$("resetBtn").onclick = async () => {
  if (!confirm("Delete all donations and releases?")) return;
  try {
    await api("reset", "POST");
    broken = -1; $("verifyMsg").textContent = "";
    await refresh();
    toast("All data cleared.", true);
  } catch (e) { toast(e.message, false); }
};
document.querySelectorAll(".chip").forEach(c => c.onclick = () => $("donateAmount").value = c.dataset.amt);
document.querySelectorAll(".tab").forEach(t => t.onclick = () => {
  filter = t.dataset.f;
  document.querySelectorAll(".tab").forEach(x => x.classList.toggle("active", x === t));
  render();
});
$("poolTable").onclick = e => {
  const row = e.target.closest("tr");
  if (!row || row.dataset.i === undefined) return;
  $("donatePool").value = $("releasePool").value = row.dataset.i;
  toast("Selected: " + pools.find(p => p.id == row.dataset.i).name, true);
};

refresh().catch(e => toast("Cannot reach server: " + e.message, false));
