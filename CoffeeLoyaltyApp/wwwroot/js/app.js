async function postJson(url, data) {
  const res = await fetch(url, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data)
  });
  return res;
}

// Login
const loginForm = document.getElementById('loginForm');
if (loginForm) {
  loginForm.addEventListener('submit', async e => {
    e.preventDefault();
    const email = document.getElementById('email').value;
    const password = document.getElementById('password').value;
    const res = await postJson('/api/auth/login', { email, password });
    if (res.ok) location.href = '/dashboard.html';
    else alert('Invalid credentials');
  });
}

// Register
const regForm = document.getElementById('registerForm');
if (regForm) {
  regForm.addEventListener('submit', async e => {
    e.preventDefault();
    const email = document.getElementById('regEmail').value;
    const password = document.getElementById('regPassword').value;
    const res = await postJson('/api/auth/register', { email, password });
    if (res.ok) { alert('Registered, please login'); location.href = '/'; }
    else { const j = await res.json(); alert(j.error || 'Registration failed'); }
  });
}

// Dashboard actions
const buyBtn = document.getElementById('buyBtn');
const purchaseBtn = document.getElementById('purchaseBtn');
const logoutBtn = document.getElementById('logoutBtn');
const coffeesEl = document.getElementById('coffees');
const freeEl = document.getElementById('free');
const modal = document.getElementById('qrcodeModal');
const closeModal = document.getElementById('closeModal');

async function fetchMe() {
  const res = await fetch('/api/user/me');
  if (res.status === 401) { location.href = '/'; return; }
  const j = await res.json();
  if (coffeesEl) coffeesEl.textContent = j.coffees;
  if (freeEl) freeEl.textContent = j.freeCoffees;
}

if (buyBtn) buyBtn.addEventListener('click', async () => {
  if (modal) modal.style.display = 'flex';
});
if (closeModal) closeModal.addEventListener('click', () => { if (modal) modal.style.display = 'none'; });

// Close modal when clicking on backdrop
if (modal) {
  modal.addEventListener('click', (e) => {
    if (e.target === modal) modal.style.display = 'none';
  });
}

// Close modal with Escape key
document.addEventListener('keydown', (e) => {
  if (e.key === 'Escape' && modal && modal.style.display === 'flex') {
    modal.style.display = 'none';
  }
});

if (purchaseBtn) purchaseBtn.addEventListener('click', async () => {
  const res = await fetch('/api/user/purchase', { method: 'POST' });
  if (res.status === 401) location.href = '/';
  const j = await res.json();
  if (coffeesEl) coffeesEl.textContent = j.coffees;
  if (freeEl) freeEl.textContent = j.freeCoffees;
});

if (logoutBtn) logoutBtn.addEventListener('click', async () => {
  await postJson('/api/auth/logout', {});
  location.href = '/';
});

// On dashboard load
if (location.pathname.endsWith('dashboard.html')) {
  fetchMe();
}
