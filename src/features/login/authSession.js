import { sendJson } from '../../adapters/outbound/http/httpClient';

const TOKEN_KEY = 'internup:jwt';
const SESSION_KEY = 'internup:auth-user';
const LEGACY_SESSION_KEY = 'internup:demo-user';

function clearLegacyStorage() {
  window.localStorage.removeItem(TOKEN_KEY);
  window.localStorage.removeItem(SESSION_KEY);
  window.localStorage.removeItem(LEGACY_SESSION_KEY);
  window.localStorage.removeItem('internup:registered-users');
  window.localStorage.removeItem('internup:student-approvals');
}

function clearSession() {
  window.sessionStorage.removeItem(TOKEN_KEY);
  window.sessionStorage.removeItem(SESSION_KEY);
}

function isExpired(token) {
  try {
    const payload = JSON.parse(atob(token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')));
    return typeof payload.exp !== 'number' || payload.exp * 1000 <= Date.now();
  } catch {
    return true;
  }
}

function saveSession(auth) {
  clearLegacyStorage();
  window.sessionStorage.setItem(TOKEN_KEY, auth.token);
  window.sessionStorage.setItem(SESSION_KEY, JSON.stringify(auth.user));
  window.dispatchEvent(new Event('internup:auth-change'));
  return auth.user;
}

export async function loginWithAccount(role, email, password) {
  const auth = await sendJson('POST', '/api/auth/login', { email, password });
  if (auth.user.role !== role && auth.user.role !== 'admin') {
    throw new Error('Emaili ose fjalëkalimi nuk është i saktë për këtë lloj llogarie.');
  }
  return saveSession(auth);
}

export async function registerAccount({ role, email, password, name, profile }) {
  const auth = await sendJson('POST', '/api/auth/register', { role, email, password, name, profile });
  return saveSession(auth);
}

export function getCurrentUser() {
  clearLegacyStorage();
  const token = window.sessionStorage.getItem(TOKEN_KEY);
  if (!token || isExpired(token)) {
    clearSession();
    return null;
  }
  try {
    const value = window.sessionStorage.getItem(SESSION_KEY);
    return value ? JSON.parse(value) : null;
  } catch {
    return null;
  }
}

export function setStudentApproval(email, approved) {
  const current = getCurrentUser();
  if (current?.role !== 'student' || current.email !== String(email ?? '').trim().toLowerCase()) return;
  const next = { ...current, profile: { ...current.profile, approved } };
  window.sessionStorage.setItem(SESSION_KEY, JSON.stringify(next));
  window.dispatchEvent(new Event('internup:auth-change'));
}

export function logoutUser() {
  clearSession();
  clearLegacyStorage();
  window.dispatchEvent(new Event('internup:auth-change'));
}
