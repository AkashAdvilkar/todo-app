import { useState } from "react";
import { login, register } from "./api.js";

const DEMO = { email: "demo@example.com", password: "Demo@1234" };

export default function Login({ onAuthenticated }) {
  const [mode, setMode] = useState("signin"); // "signin" | "signup"
  const [displayName, setDisplayName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  const isSignUp = mode === "signup";

  async function handleSubmit(e) {
    e.preventDefault();
    setError("");
    setBusy(true);
    try {
      const result = isSignUp
        ? await register(displayName, email, password)
        : await login(email, password);
      onAuthenticated(result);
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  function switchMode() {
    setMode(isSignUp ? "signin" : "signup");
    setError("");
  }

  return (
    <main className="shell auth">
      <header className="head">
        <h1>Todo list</h1>
        <p className="tally">{isSignUp ? "Create an account to start your list." : "Sign in to see your tasks."}</p>
      </header>

      <form className="card" onSubmit={handleSubmit}>
        <h2>{isSignUp ? "Create account" : "Sign in"}</h2>

        {isSignUp && (
          <label className="field">
            Name
            <input
              value={displayName}
              onChange={(e) => setDisplayName(e.target.value)}
              autoComplete="name"
              maxLength={100}
            />
          </label>
        )}

        <label className="field">
          Email
          <input
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            autoComplete="email"
            required
          />
        </label>

        <label className="field">
          Password
          <input
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            autoComplete={isSignUp ? "new-password" : "current-password"}
            minLength={isSignUp ? 8 : undefined}
            required
          />
          {isSignUp && <small>At least 8 characters.</small>}
        </label>

        {error && <p className="error" role="alert">{error}</p>}

        <button className="primary" type="submit" disabled={busy}>
          {busy ? "Please wait…" : isSignUp ? "Create account" : "Sign in"}
        </button>

        <p className="switch">
          {isSignUp ? "Already have an account?" : "New here?"}{" "}
          <button type="button" className="link" onClick={switchMode}>
            {isSignUp ? "Sign in" : "Create an account"}
          </button>
        </p>
      </form>     
    </main>
  );
}
