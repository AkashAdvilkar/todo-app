import { useEffect, useState } from "react";
import { clearSession, getSession, saveSession, setUnauthorizedHandler } from "./api.js";
import Login from "./Login.jsx";
import TodoPage from "./TodoPage.jsx";

export default function App() {
  const [session, setSession] = useState(getSession);

  useEffect(() => {
    setUnauthorizedHandler(() => setSession(null));
  }, []);

  const handleAuthenticated = (s) => {
    saveSession(s);
    setSession(s);
  };

  const handleLogout = () => {
    clearSession();
    setSession(null);
  };

  return session ? (
    <TodoPage session={session} onLogout={handleLogout} />
  ) : (
    <Login onAuthenticated={handleAuthenticated} />
  );
}
