const API = "";
let state = { token: localStorage.getItem("smartdairy_token"), view: "dashboard", farmers: [], collections: [], payments: [] };

const icons = {
  dashboard: "▦", farmers: "♙", milk: "◉", payments: "₹", reports: "▤"
};

function escapeHtml(value) {
  return String(value ?? "").replace(/[&<>"']/g, char => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#039;" }[char]));
}

function formatNumber(value, digits = 0) {
  return Number(value || 0).toLocaleString("en-IN", { maximumFractionDigits: digits, minimumFractionDigits: digits });
}

function unwrap(result) {
  return result && Object.prototype.hasOwnProperty.call(result, "data") ? result.data : result;
}

async function api(path, options = {}) {
  const headers = { "Content-Type": "application/json", ...(options.headers || {}) };
  if (state.token) headers.Authorization = `Bearer ${state.token}`;
  const response = await fetch(API + path, { ...options, headers });
  const text = await response.text();
  let data = {};
  try { data = text ? JSON.parse(text) : {}; } catch { data = { message: text }; }
  if (!response.ok) throw new Error(data.message || data.Message || "Request failed");
  return data;
}

function toast(message) {
  const old = document.querySelector(".toast");
  if (old) old.remove();
  const node = document.createElement("div");
  node.className = "toast";
  node.textContent = message;
  document.body.appendChild(node);
  requestAnimationFrame(() => node.classList.add("show"));
  setTimeout(() => node.remove(), 3000);
}

function renderLogin(register = false) {
  document.getElementById("app").innerHTML = `
    <main class="login-page">
      <section class="login-art">
        <div class="login-art-inner">
          <div class="brand-large"><div class="brand-mark">S</div><span>Smart Dairy</span></div>
          <h1>आत्ताच दूध संकलनाची डिजिटल व्यवस्था सुरू करा.</h1>
          <p>शेतकरी, दूध संकलन, दर, देयके आणि अहवाल एका सोप्या डॅशबोर्डमध्ये सांभाळा.</p>
        </div>
      </section>
      <section class="login-card-wrap">
        <form class="login-card" id="auth-form">
          <h2>${register ? "नवीन खाते" : "स्वागत आहे"}</h2>
          <p>${register ? "तुमची माहिती भरा" : "तुमच्या खात्यात लॉगिन करा"}</p>
          <div id="auth-error" class="error-box"></div>
          ${register ? `<div class="field"><label>पूर्ण नाव</label><input name="fullName" required></div>` : ""}
          <div class="field"><label>ई-मेल</label><input name="email" type="email" required placeholder="name@example.com"></div>
          <div class="field"><label>पासवर्ड</label><input name="password" type="password" required minlength="6"></div>
          ${register ? `<div class="field"><label>भूमिका</label><select name="role"><option>Admin</option><option>Operator</option></select></div>` : ""}
          <button class="primary-btn" type="submit">${register ? "खाते तयार करा" : "लॉगिन करा"}</button>
          <div class="auth-switch">${register ? "आधीच खाते आहे?" : "नवीन वापरकर्ता?"} <button type="button" class="link-btn" id="auth-switch">${register ? "लॉगिन" : "नोंदणी करा"}</button></div>
        </form>
      </section>
    </main>`;

  document.getElementById("auth-switch").onclick = () => renderLogin(!register);
  document.getElementById("auth-form").onsubmit = async event => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const error = document.getElementById("auth-error");
    error.classList.remove("show");
    try {
      if (register) {
        await api("/api/Auth/Register", { method: "POST", body: JSON.stringify({
          fullName: form.get("fullName"), email: form.get("email"), password: form.get("password"), role: form.get("role")
        }) });
        toast("खाते तयार झाले");
        renderLogin(false);
      } else {
        const result = await api("/api/Auth/Login", { method: "POST", body: JSON.stringify({
          email: form.get("email"), password: form.get("password")
        }) });
        state.token = result.token || result.Token;
        localStorage.setItem("smartdairy_token", state.token);
        renderApp();
      }
    } catch (err) {
      error.textContent = err.message;
      error.classList.add("show");
    }
  };
}

function shell(title, content) {
  const now = new Intl.DateTimeFormat("mr-IN", { day: "numeric", month: "short", year: "numeric" }).format(new Date());
  document.getElementById("app").innerHTML = `
    <div class="app-shell">
      <aside class="sidebar" id="sidebar">
        <div class="sidebar-brand"><div class="brand-mark">S</div><span>Smart Dairy</span></div>
        <nav class="nav">
          ${navItem("dashboard", "डॅशबोर्ड", "dashboard")}
          ${navItem("farmers", "शेतकरी", "farmers")}
          ${navItem("collections", "दूध संकलन", "milk")}
          ${navItem("payments", "देयके", "payments")}
          ${navItem("reports", "अहवाल", "reports")}
        </nav>
        <div class="sidebar-user">
          <div class="avatar">S</div>
          <div class="meta"><strong>डेरी प्रशासक</strong><span>Admin</span></div>
          <button class="logout-btn" id="logout" title="लॉगआउट">⏻</button>
        </div>
      </aside>
      <main class="main">
        <header class="topbar">
          <div style="display:flex;align-items:center;gap:8px"><button class="mobile-menu" id="mobile-menu">☰</button><h2>${title}</h2></div>
          <div class="top-actions"><span class="date-pill">${now}</span></div>
        </header>
        <div class="content">${content}</div>
      </main>
    </div>`;

  document.querySelectorAll(".nav-btn").forEach(button => button.onclick = () => {
    state.view = button.dataset.view;
    renderApp();
  });
  document.getElementById("logout").onclick = () => {
    localStorage.removeItem("smartdairy_token");
    state.token = null;
    renderLogin(false);
  };
  document.getElementById("mobile-menu").onclick = () => document.getElementById("sidebar").classList.toggle("open");
}

function navItem(view, label, iconKey) {
  return `<button class="nav-btn ${state.view === view ? "active" : ""}" data-view="${view}"><span class="nav-icon">${icons[iconKey]}</span><span>${label}</span></button>`;
}

async function renderApp() {
  if (!state.token) return renderLogin(false);
  if (state.view === "dashboard") await renderDashboard();
  if (state.view === "farmers") await renderFarmers();
  if (state.view === "collections") await renderCollections();
  if (state.view === "payments") await renderPayments();
  if (state.view === "reports") await renderReports();
}

async function renderDashboard() {
  shell("डॅशबोर्ड", `<div id="dashboard-loading" class="empty">माहिती लोड होत आहे...</div>`);
  try {
    const [dashboardResult, collectionsResult] = await Promise.all([
      api("/api/Dashboard"),
      api("/api/MilkCollection")
    ]);
    const d = unwrap(dashboardResult) || {};
    state.collections = unwrap(collectionsResult) || [];
    const recent = [...state.collections].sort((a,b) => new Date(b.collectionDate)-new Date(a.collectionDate)).slice(0,5);
    const bars = buildMilkBars(state.collections);
    shell("डॅशबोर्ड", `
      <section class="metrics">
        ${metric("एकूण शेतकरी", d.totalFarmers || d.TotalFarmers || 0, "नोंदणीकृत", "♙")}
        ${metric("आजचे दूध", `${formatNumber(d.todayMilkCollection || d.TodayMilkCollection || 0, 1)} ली.`, "आजचे संकलन", "◉")}
        ${metric("एकूण दूध", `${formatNumber(d.totalMilkCollection || d.TotalMilkCollection || 0, 1)} ली.`, "एकूण संकलन", "◒")}
        ${metric("एकूण देयके", `₹${formatNumber(d.totalPayments || d.TotalPayments || 0)}`, "देयक रक्कम", "₹")}
      </section>
      <section class="grid-2">
        <div class="card">
          <div class="card-head"><h3>दूध संकलन ट्रेंड</h3><span class="status">Last 7 entries</span></div>
          <div class="card-body"><div class="chart">${bars}</div></div>
        </div>
        <div class="card">
          <div class="card-head"><h3>शेतकरी स्थिती</h3></div>
          <div class="card-body">
            ${metricMini("सक्रिय शेतकरी", d.activeFarmers || d.ActiveFarmers || 0)}
            ${metricMini("एकूण नोंद", d.totalFarmers || d.TotalFarmers || 0)}
            ${metricMini("आजचे संकलन", `${formatNumber(d.todayMilkCollection || d.TodayMilkCollection || 0, 1)} ली.`)}
          </div>
        </div>
      </section>
      <section class="card" style="margin-top:16px">
        <div class="card-head"><h3>अलीकडचे दूध संकलन</h3><button class="link-btn" onclick="state.view='collections';renderApp()">सर्व पहा</button></div>
        <div class="table-wrap">${collectionTable(recent, false)}</div>
      </section>`);
  } catch (err) {
    shell("डॅशबोर्ड", `<div class="card"><div class="card-body"><div class="error-box show">${escapeHtml(err.message)}. कृपया API Database configuration तपासा.</div></div></div>`);
  }
}

function metric(title, value, sub, icon) {
  return `<div class="metric"><div class="metric-head"><span>${title}</span><div class="metric-icon">${icon}</div></div><div class="metric-value">${escapeHtml(value)}</div><div class="metric-sub">${sub}</div></div>`;
}

function metricMini(label, value) {
  return `<div style="display:flex;justify-content:space-between;padding:11px 0;border-bottom:1px solid #edf2ef"><span style="color:var(--muted);font-size:13px">${label}</span><strong>${escapeHtml(value)}</strong></div>`;
}

function buildMilkBars(collections) {
  const last = [...collections].sort((a,b) => new Date(a.collectionDate)-new Date(b.collectionDate)).slice(-7);
  if (!last.length) return `<div class="empty" style="width:100%;align-self:center">अद्याप नोंद नाही</div>`;
  const max = Math.max(...last.map(x => Number(x.liters || 0)), 1);
  return last.map(x => {
    const height = Math.max(4, Number(x.liters || 0) / max * 165);
    const date = new Date(x.collectionDate).toLocaleDateString("en-IN", { day: "2-digit", month: "short" });
    return `<div class="bar-col"><span class="bar-value">${formatNumber(x.liters,1)}</span><div class="bar" style="height:${height}px"></div><span class="bar-label">${date}</span></div>`;
  }).join("");
}

async function renderFarmers() {
  shell("शेतकरी", `<div class="empty">माहिती लोड होत आहे...</div>`);
  try {
    state.farmers = unwrap(await api("/api/Farmer")) || [];
    shell("शेतकरी", `
      <div class="page-toolbar"><input class="search" id="farmer-search" placeholder="नाव, कोड किंवा गाव शोधा"><button class="primary-btn" id="add-farmer">+ शेतकरी जोडा</button></div>
      <div class="card"><div class="table-wrap" id="farmer-table">${farmerTable(state.farmers)}</div></div>
      <div id="farmer-form-card"></div>`);
    document.getElementById("farmer-search").oninput = event => renderFilteredFarmerTable(event.target.value);
    document.getElementById("add-farmer").onclick = () => showFarmerForm();
  } catch (err) { shell("शेतकरी", `<div class="card"><div class="card-body"><div class="error-box show">${escapeHtml(err.message)}</div></div></div>`); }
}

function farmerTable(items) {
  if (!items.length) return `<div class="empty">शेतकरी नोंद आढळली नाही</div>`;
  return `<table><thead><tr><th>कोड</th><th>नाव</th><th>मोबाइल</th><th>गाव</th><th>स्थिती</th><th></th></tr></thead><tbody>${items.map(f => `<tr>
    <td><strong>${escapeHtml(f.farmerCode)}</strong></td><td>${escapeHtml(f.farmerName)}</td><td>${escapeHtml(f.mobile)}</td><td>${escapeHtml(f.village)}</td>
    <td><span class="status ${f.isActive ? "" : "pending"}">${f.isActive ? "सक्रिय" : "निष्क्रिय"}</span></td>
    <td><button class="action-btn" title="Edit" onclick="showFarmerForm(${f.farmerId})">✎</button> <button class="action-btn delete" title="Delete" onclick="deleteFarmer(${f.farmerId})">×</button></td>
  </tr>`).join("")}</tbody></table>`;
}

function renderFilteredFarmerTable(query) {
  const q = query.toLower().trim();
  const filtered = state.farmers.filter(f => [f.farmerCode,f.farmerName,f.mobile,f.village].some(v => String(v||"").toLower().includes(q)));
  document.getElementById("farmer-table").innerHTML = farmerTable(filtered);
}

function showFarmerForm(id) {
  const farmer = id ? state.farmers.find(f => f.farmerId === id) : null;
  document.getElementById("farmer-form-card").innerHTML = `
    <div class="card" style="margin-top:16px"><div class="card-head"><h3>${farmer ? "शेतकरी बदला" : "नवीन शेतकरी"}</h3></div>
      <form class="card-body" id="farmer-form">
        <div class="form-grid">
          <div class="field"><label>शेतकरी कोड</label><input name="farmerCode" required value="${escapeHtml(farmer?.farmerCode || "")}"></div>
          <div class="field"><label>नाव</label><input name="farmerName" required value="${escapeHtml(farmer?.farmerName || "")}"></div>
          <div class="field"><label>मोबाइल</label><input name="mobile" value="${escapeHtml(farmer?.mobile || "")}"></div>
          <div class="field"><label>गाव</label><input name="village" value="${escapeHtml(farmer?.village || "")}"></div>
          <div class="field wide"><label>पत्ता</label><input name="address" value="${escapeHtml(farmer?.address || "")}"></div>
        </div>
        <div class="form-actions"><button type="button" class="secondary-btn" onclick="document.getElementById('farmer-form-card').innerHTML=''">रद्द</button><button class="primary-btn" type="submit">जतन करा</button></div>
      </form>
    </div>`;
  document.getElementById("farmer-form").onsubmit = async event => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const body = { farmerId: farmer?.farmerId || 0, farmerCode: form.get("farmerCode"), farmerName: form.get("farmerName"), mobile: form.get("mobile"), village: form.get("village"), address: form.get("address"), isActive: farmer?.isActive ?? true };
    try {
      await api(farmer ? "/api/Farmer" : "/api/Farmer", { method: farmer ? "PUT" : "POST", body: JSON.stringify(body) });
      toast("शेतकरी नोंद जतन झाली");
      renderFarmers();
    } catch (err) { toast(err.message); }
  };
}

async function deleteFarmer(id) {
  if (!confirm("ही शेतकरी नोंद हटवायची?")) return;
  try { await api(`/api/Farmer/${id}`, { method: "DELETE" }); toast("शेतकरी हटवली"); renderFarmers(); }
  catch (err) { toast(err.message); }
}

function collectionTable(items, actions = true) {
  if (!items.length) return `<div class="empty">दूध संकलन नोंद नाही</div>`;
  return `<table><thead><tr><th>तारीख</th><th>शिफ्ट</th><th>प्राणी</th><th>लिटर</th><th>फॅट</th><th>SNF</th><th>रक्कम</th>${actions ? "<th></th>" : ""}</tr></thead><tbody>${items.map(c => `<tr>
    <td>${new Date(c.collectionDate).toLocaleDateString("en-IN")}</td><td>${escapeHtml(c.shift)}</td><td>${escapeHtml(c.animalType)}</td><td>${formatNumber(c.liters,2)}</td><td>${formatNumber(c.fat,2)}</td><td>${formatNumber(c.snf,2)}</td><td>₹${formatNumber(c.amount,2)}</td>
    ${actions ? `<td><button class="action-btn delete" title="Delete" onclick="deleteCollection(${c.collectionId})">×</button></td>` : ""}
  </tr>`).join("")}</tbody></table>`;
}

async function renderCollections() {
  shell("दूध संकलन", `<div class="empty">माहिती लोड होत आहे...</div>`);
  try {
    const [collectionResult, farmerResult] = await Promise.all([api("/api/MilkCollection"), api("/api/Farmer")]);
    state.collections = unwrap(collectionResult) || [];
    state.farmers = unwrap(farmerResult) || [];
    shell("दूध संकलन", `
      <div class="page-toolbar"><input class="search" id="collection-search" placeholder="शिफ्ट किंवा प्राणी प्रकार शोधा"><button class="primary-btn" id="add-collection">+ संकलन जोडा</button></div>
      <div class="card"><div class="table-wrap" id="collection-table">${collectionTable(state.collections)}</div></div>
      <div id="collection-form-card"></div>`);
    document.getElementById("collection-search").oninput = event => {
      const q = event.target.value.toLower().trim();
      const filtered = state.collections.filter(c => [c.shift,c.animalType].some(v => String(v||"").toLower().includes(q)));
      document.getElementById("collection-table").innerHTML = collectionTable(filtered);
    };
    document.getElementById("add-collection").onclick = showCollectionForm;
  } catch (err) { shell("दूध संकलन", `<div class="card"><div class="card-body"><div class="error-box show">${escapeHtml(err.message)}</div></div></div>`); }
}

function showCollectionForm() {
  const date = new Date().toISOString().slice(0,10);
  document.getElementById("collection-form-card").innerHTML = `
    <div class="card" style="margin-top:16px"><div class="card-head"><h3>नवीन दूध संकलन</h3></div>
      <form class="card-body" id="collection-form">
        <div class="form-grid">
          <div class="field"><label>शेतकरी</label><select name="farmerId" required>${state.farmers.map(f => `<option value="${f.farmerId}">${escapeHtml(f.farmerName)} (${escapeHtml(f.farmerCode)})</option>`).join("")}</select></div>
          <div class="field"><label>तारीख</label><input name="collectionDate" type="date" required value="${date}"></div>
          <div class="field"><label>शिफ्ट</label><select name="shift"><option>Morning</option><option>Evening</option></select></div>
          <div class="field"><label>प्राणी प्रकार</label><select name="animalType"><option>Cow</option><option>Buffalo</option></select></div>
          <div class="field"><label>लिटर</label><input name="liters" type="number" min="0" step="0.01" required></div>
          <div class="field"><label>फॅट (%)</label><input name="fat" type="number" min="0" step="0.01" required></div>
          <div class="field"><label>SNF (%)</label><input name="snf" type="number" min="0" step="0.01" required></div>
          <div class="field"><label>दर</label><input name="rate" type="number" min="0" step="0.01" required></div>
          <div class="field"><label>रक्कम</label><input name="amount" type="number" min="0" step="0.01" required></div>
        </div>
        <div class="form-actions"><button type="button" class="secondary-btn" onclick="document.getElementById('collection-form-card').innerHTML=''">रद्द</button><button class="primary-btn" type="submit">जतन करा</button></div>
      </form>
    </div>`;
  const liters = document.querySelector('[name="liters"]');
  const rate = document.querySelector('[name="rate"]');
  const amount = document.querySelector('[name="amount"]');
  function calculate() { amount.value = (Number(liters.value || 0) * Number(rate.value || 0)).toFixed(2); }
  liters.oninput = calculate; rate.oninput = calculate;
  document.getElementById("collection-form").onsubmit = async event => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const body = { collectionId:0, farmerId:Number(form.get("farmerId")), collectionDate:new Date(form.get("collectionDate")).toISOString(), shift:form.get("shift"), animalType:form.get("animalType"), liters:Number(form.get("liters")), fat:Number(form.get("fat")), snf:Number(form.get("snf")), rate:Number(form.get("rate")), amount:Number(form.get("amount")) };
    try { await api("/api/MilkCollection", { method:"POST", body:JSON.stringify(body) }); toast("दूध संकलन जतन झाले"); renderCollections(); }
    catch (err) { toast(err.message); }
  };
}

async function deleteCollection(id) {
  if (!confirm("ही संकलन नोंद हटवायची?")) return;
  try { await api(`/api/MilkCollection/${id}`, { method:"DELETE" }); toast("संकलन नोंद हटवली"); renderCollections(); }
  catch (err) { toast(err.message); }
}

function paymentTable(items) {
  if (!items.length) return `<div class="empty">देयके आढळली नाहीत</div>`;
  return `<table><thead><tr><th>तारीख</th><th>शेतकरी</th><th>रक्कम</th><th>पद्धत</th><th>स्थिती</th><th></th></tr></thead><tbody>${items.map(p => `<tr>
    <td>${new Date(p.paymentDate).toLocaleDateString("en-IN")}</td><td>${escapeHtml(p.farmer?.farmerName || p.farmerId)}</td><td><strong>₹${formatNumber(p.totalAmount,2)}</strong></td><td>${escapeHtml(p.paymentMode)}</td>
    <td><span class="status ${p.status === "Pending" ? "pending" : ""}">${escapeHtml(p.status)}</span></td>
    <td><button class="action-btn delete" title="Delete" onclick="deletePayment(${p.paymentId})">×</button></td>
  </tr>`).join("")}</tbody></table>`;
}

async function renderPayments() {
  shell("देयके", `<div class="empty">माहिती लोड होत आहे...</div>`);
  try {
    const [paymentResult, farmerResult] = await Promise.all([api("/api/Payment"), api("/api/Farmer")]);
    state.payments = unwrap(paymentResult) || [];
    state.farmers = unwrap(farmerResult) || [];
    shell("देयके", `
      <div class="page-toolbar"><input class="search" id="payment-search" placeholder="शेतकरी किंवा पद्धत शोधा"><button class="primary-btn" id="add-payment">+ देयक जोडा</button></div>
      <div class="card"><div class="table-wrap" id="payment-table">${paymentTable(state.payments)}</div></div>
      <div id="payment-form-card"></div>`);
    document.getElementById("payment-search").oninput = event => {
      const q = event.target.value.toLower().trim();
      const filtered = state.payments.filter(p => [p.paymentMode,p.status,p.farmer?.farmerName].some(v => String(v||"").toLower().includes(q)));
      document.getElementById("payment-table").innerHTML = paymentTable(filtered);
    };
    document.getElementById("add-payment").onclick = showPaymentForm;
  } catch (err) { shell("देयके", `<div class="card"><div class="card-body"><div class="error-box show">${escapeHtml(err.message)}</div></div></div>`); }
}

function showPaymentForm() {
  const date = new Date().toISOString().slice(0,10);
  document.getElementById("payment-form-card").innerHTML = `
    <div class="card" style="margin-top:16px"><div class="card-head"><h3>नवीन देयक</h3></div>
      <form class="card-body" id="payment-form"><div class="form-grid">
        <div class="field"><label>शेतकरी</label><select name="farmerId" required>${state.farmers.map(f => `<option value="${f.farmerId}">${escapeHtml(f.farmerName)} (${escapeHtml(f.farmerCode)})</option>`).join("")}</select></div>
        <div class="field"><label>तारीख</label><input name="paymentDate" type="date" required value="${date}"></div>
        <div class="field"><label>रक्कम</label><input name="totalAmount" type="number" min="0" step="0.01" required></div>
        <div class="field"><label>पद्धत</label><select name="paymentMode"><option>Cash</option><option>UPI</option><option>Bank Transfer</option></select></div>
        <div class="field"><label>स्थिती</label><select name="status"><option>Pending</option><option>Paid</option></select></div>
      </div><div class="form-actions"><button type="button" class="secondary-btn" onclick="document.getElementById('payment-form-card').innerHTML=''">रद्द</button><button class="primary-btn" type="submit">जतन करा</button></div></form>
    </div>`;
  document.getElementById("payment-form").onsubmit = async event => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const body = { paymentId:0, farmerId:Number(form.get("farmerId")), paymentDate:new Date(form.get("paymentDate")).toISOString(), totalAmount:Number(form.get("totalAmount")), paymentMode:form.get("paymentMode"), status:form.get("status") };
    try { await api("/api/Payment", { method:"POST", body:JSON.stringify(body) }); toast("देयक जतन झाले"); renderPayments(); }
    catch (err) { toast(err.message); }
  };
}

async function deletePayment(id) {
  if (!confirm("हे देयक हटवायचे?")) return;
  try { await api(`/api/Payment/${id}`, { method:"DELETE" }); toast("देयक हटवले"); renderPayments(); }
  catch (err) { toast(err.message); }
}

async function renderReports() {
  shell("अहवाल", `<div class="card"><div class="card-body"><div class="form-grid">
    <div class="field"><label>तारीख</label><input id="daily-date" type="date" value="${new Date().toISOString().slice(0,10)}"></div>
    <div class="field"><label>महिना</label><input id="month" type="number" min="1" max="12" value="${new Date().getMonth()+1}"></div>
    <div class="field"><label>वर्ष</label><input id="year" type="number" min="2020" value="${new Date().getFullYear()}"></div>
  </div><div class="form-actions"><button class="primary-btn" id="load-reports">अहवाल पहा</button></div></div></div><div id="report-result" style="margin-top:16px"></div>`);
  document.getElementById("load-reports").onclick = async () => {
    const date = document.getElementById("daily-date").value;
    const month = document.getElementById("month").value;
    const year = document.getElementById("year").value;
    const target = document.getElementById("report-result");
    target.innerHTML = `<div class="empty">अहवाल लोड होत आहे...</div>`;
    try {
      const [dailyRaw, monthlyRaw] = await Promise.all([
        api(`/api/Reports/daily?date=${encodeURIComponent(date)}`),
        api(`/api/Reports/monthly?month=${month}&year=${year}`)
      ]);
      const daily = unwrap(dailyRaw) || {};
      const monthly = unwrap(monthlyRaw) || {};
      const dailyRows = Array.isArray(daily) ? daily : (daily.items || []);
      const monthlyRows = Array.isArray(monthly) ? monthly : (monthly.items || []);
      const dailyLiters = dailyRows.reduce((sum, row) => sum + Number(row.liters || row.Liters || 0), 0);
      const dailyAmount = dailyRows.reduce((sum, row) => sum + Number(row.amount || row.Amount || 0), 0);
      const monthlyLiters = monthlyRows.reduce((sum, row) => sum + Number(row.totalLiters || row.TotalLiters || 0), 0);
      const monthlyAmount = monthlyRows.reduce((sum, row) => sum + Number(row.totalAmount || row.TotalAmount || 0), 0);
      target.innerHTML = `<div class="metrics" style="grid-template-columns:repeat(2,minmax(0,1fr))">
        ${metric("दैनिक दूध", `${formatNumber(dailyLiters,2)} ली.`, date, "◉")}
        ${metric("दैनिक रक्कम", `₹${formatNumber(dailyAmount,2)}`, date, "₹")}
        ${metric("मासिक दूध", `${formatNumber(monthlyLiters,2)} ली.`, `${month}/${year}`, "◒")}
        ${metric("मासिक रक्कम", `₹${formatNumber(monthlyAmount,2)}`, `${month}/${year}`, "₹")}
      </div>`;
    } catch (err) { target.innerHTML = `<div class="card"><div class="card-body"><div class="error-box show">${escapeHtml(err.message)}</div></div></div>`; }
  };
}

renderApp();
