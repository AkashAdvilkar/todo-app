import { useEffect, useMemo, useState } from "react";
import { addTodo, getTodos, removeTodo, toggleTodo } from "./api.js";

const FILTERS = [
  { key: "all", label: "All" },
  { key: "pending", label: "Pending" },
  { key: "done", label: "Done" },
];

export default function TodoPage({ session, onLogout }) {
  const [todos, setTodos] = useState([]);
  const [title, setTitle] = useState("");
  const [filter, setFilter] = useState("all");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    getTodos()
      .then(setTodos)
      .catch((e) => setError(e.message))
      .finally(() => setLoading(false));
  }, []);

  const counts = useMemo(() => {
    const done = todos.filter((t) => t.isDone).length;
    return { all: todos.length, done, pending: todos.length - done };
  }, [todos]);

  const visible = useMemo(() => {
    if (filter === "done") return todos.filter((t) => t.isDone);
    if (filter === "pending") return todos.filter((t) => !t.isDone);
    return todos;
  }, [todos, filter]);

  async function run(action) {
    setError("");
    try {
      await action();
    } catch (e) {
      setError(e.message);
    }
  }

  const handleAdd = (e) => {
    e.preventDefault();
    const text = title.trim();
    if (!text) return;
    run(async () => {
      const created = await addTodo(text);
      setTodos((prev) => [created, ...prev]);
      setTitle("");
    });
  };

  const handleToggle = (id) =>
    run(async () => {
      const updated = await toggleTodo(id);
      setTodos((prev) => prev.map((t) => (t.id === id ? updated : t)));
    });

  const handleRemove = (id) =>
    run(async () => {
      await removeTodo(id);
      setTodos((prev) => prev.filter((t) => t.id !== id));
    });

  const emptyMessage = {
    all: "No tasks yet. Add your first one above.",
    pending: "Nothing pending. Nice work.",
    done: "No finished tasks yet. Tick one off to see it here.",
  }[filter];

  return (
    <main className="shell">
      <div className="account">
        <span>
          Signed in as <strong>{session.displayName}</strong>
        </span>
        <button className="link" onClick={onLogout}>Sign out</button>
      </div>

      <header className="head">
        <h1>Todo list</h1>
        <p className="tally">
          <strong>{counts.pending}</strong> pending, <strong>{counts.done}</strong> done
        </p>
      </header>

      <form className="add" onSubmit={handleAdd}>
        <input
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          placeholder="What needs doing?"
          maxLength={200}
          aria-label="New task"
        />
        <button type="submit" disabled={!title.trim()}>Add task</button>
      </form>

      <nav className="filters" aria-label="Filter tasks">
        {FILTERS.map((f) => (
          <button
            key={f.key}
            className={filter === f.key ? "active" : ""}
            aria-pressed={filter === f.key}
            onClick={() => setFilter(f.key)}
          >
            {f.label} <span>{counts[f.key]}</span>
          </button>
        ))}
      </nav>

      {error && <p className="error" role="alert">{error}</p>}

      {loading ? (
        <p className="empty">Loading tasks…</p>
      ) : visible.length === 0 ? (
        <p className="empty">{emptyMessage}</p>
      ) : (
        <ul className="list">
          {visible.map((t) => (
            <li key={t.id} className={t.isDone ? "item done" : "item"}>
              <label>
                <input
                  type="checkbox"
                  checked={t.isDone}
                  onChange={() => handleToggle(t.id)}
                />
                <span className="title">{t.title}</span>
              </label>
              <button
                className="remove"
                onClick={() => handleRemove(t.id)}
                aria-label={`Remove ${t.title}`}
              >
                Remove
              </button>
            </li>
          ))}
        </ul>
      )}
    </main>
  );
}
