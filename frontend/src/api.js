const BASE = import.meta.env.VITE_API_URL ?? "http://localhost:5000/api";
const SESSION_KEY = "todo.session";

export function getSession() {
  try {
    return JSON.parse(localStorage.getItem(SESSION_KEY));
  } catch {
    return null;
  }
}
export const saveSession = (s) => localStorage.setItem(SESSION_KEY, JSON.stringify(s));
export const clearSession = () => localStorage.removeItem(SESSION_KEY);

let onUnauthorized = () => {};
export const setUnauthorizedHandler = (fn) => { onUnauthorized = fn; };

async function request(path, options = {}) {
  const session = getSession();
  const res = await fetch(`${BASE}${path}`, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...(session?.token ? { Authorization: `Bearer ${session.token}` } : {}),
    },
  });

  if (res.status === 401 && !path.startsWith("/auth/")) {
    clearSession();
    onUnauthorized();
    throw new Error("Your session has expired. Sign in again.");
  }
  if (!res.ok) {
    let message = `Request failed (${res.status})`;
    try {
      const body = await res.json();
      if (body?.error) message = body.error;
    } catch { /* no JSON body */ }
    throw new Error(message);
  }
  return res.status === 204 ? null : res.json();
}

// Auth
export const login = (email, password) =>
  request("/auth/login", { method: "POST", body: JSON.stringify({ email, password }) });
export const register = (displayName, email, password) =>
  request("/auth/register", { method: "POST", body: JSON.stringify({ displayName, email, password }) });

// Todos
export const getTodos = () => request("/todos");
export const addTodo = (title) =>
  request("/todos", { method: "POST", body: JSON.stringify({ title }) });
export const toggleTodo = (id) => request(`/todos/${id}/toggle`, { method: "PATCH" });
export const removeTodo = (id) => request(`/todos/${id}`, { method: "DELETE" });
