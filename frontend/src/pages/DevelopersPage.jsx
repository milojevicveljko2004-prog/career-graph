import { useEffect, useState } from "react";
import {
  getDevelopers,
  createDeveloper,
  updateDeveloper,
  deleteDeveloper,
} from "../api/developers";

const emptyForm = {
  firstName: "",
  lastName: "",
  city: "",
  bio: "",
};

function displayOptional(value) {
  if (typeof value !== "string") {
    return "";
  }

  const text = value.trim();

  return text.toLowerCase() === "string" ? "" : text;
}

function DevelopersPage() {
  const [developers, setDevelopers] = useState([]);
  const [form, setForm] = useState({ ...emptyForm });
  const [editingId, setEditingId] = useState(null);
  const [search, setSearch] = useState("");

  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");

  async function loadDevelopers(signal) {
    setLoading(true);

    try {
      const data = await getDevelopers(signal);
      setDevelopers(data);
    } catch (error) {
      if (error.name !== "AbortError") {
        setError(`Lista nije učitana. ${error.message}`);
      }
    } finally {
      if (!signal?.aborted) {
        setLoading(false);
      }
    }
  }

  useEffect(() => {
    const controller = new AbortController();

    loadDevelopers(controller.signal);

    return () => controller.abort();
  }, []);

  function handleChange(event) {
    const { name, value } = event.target;

    setForm((previous) => ({
      ...previous,
      [name]: value,
    }));
  }

  function resetForm() {
    setForm({ ...emptyForm });
    setEditingId(null);
  }

  function startEditing(developer) {
    setEditingId(developer.id);

    setForm({
      firstName: developer.firstName,
      lastName: developer.lastName,
      city: developer.city ?? "",
      bio: developer.bio ?? "",
    });

    setError("");
    setNotice("");

    document.getElementById("developer-form")?.scrollIntoView({
      behavior: "smooth",
      block: "start",
    });

    document.getElementById("firstName")?.focus({
      preventScroll: true,
    });
  }

  async function handleSubmit(event) {
    event.preventDefault();

    setError("");
    setNotice("");

    const payload = {
      firstName: form.firstName.trim(),
      lastName: form.lastName.trim(),
      city: form.city.trim() || null,
      bio: form.bio.trim() || null,
    };

    if (!payload.firstName || !payload.lastName) {
      setError("Ime i prezime su obavezni.");
      return;
    }

    setBusy(true);

    try {
      if (editingId) {
        await updateDeveloper(editingId, payload);
        setNotice("Podaci programera su izmenjeni.");
      } else {
        await createDeveloper(payload);
        setNotice("Programer je dodat.");
      }

      resetForm();
      await loadDevelopers();
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  async function handleDelete(developer) {
    const confirmed = window.confirm(
      `Obrisati programera ${developer.firstName} ${developer.lastName}?`
    );

    if (!confirmed) {
      return;
    }

    setError("");
    setNotice("");
    setBusy(true);

    try {
      await deleteDeveloper(developer.id);

      if (editingId === developer.id) {
        resetForm();
      }

      setNotice("Programer je obrisan.");
      await loadDevelopers();
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  async function handleRefresh() {
    setError("");
    setNotice("");
    await loadDevelopers();
  }

  const normalizedSearch = search.trim().toLocaleLowerCase("sr");

  const filteredDevelopers = developers.filter((developer) => {
    const text =
      `${developer.firstName} ${developer.lastName} ${developer.city ?? ""}`;

    return text.toLocaleLowerCase("sr").includes(normalizedSearch);
  });

  const disabled = loading || busy;

  return (
    <div className="app">

      <main className="container">
        <section className="page-heading">
          <div>
            <p className="eyebrow">Profesionalna mreža</p>
            <h1>Programeri</h1>
            <p className="subtitle">
              Dodaj programere i održavaj njihove osnovne podatke.
            </p>
          </div>

          <div className="count">
            <strong>{loading ? "…" : developers.length}</strong>
            <span>Ukupno programera</span>
          </div>
        </section>

        {error && (
          <div className="message error" role="alert">
            {error}
          </div>
        )}

        {notice && (
          <div className="message success" role="status">
            {notice}
          </div>
        )}

        <div className="content-grid">
          <section className="panel" aria-labelledby="list-title">
            <div className="panel-heading">
              <h2 id="list-title">Lista programera</h2>

              <button
                type="button"
                className="button secondary"
                onClick={handleRefresh}
                disabled={disabled}
              >
                Osveži
              </button>
            </div>

            <label className="search-label" htmlFor="search">
              Pretraga po imenu, prezimenu ili gradu
            </label>

            <input
              id="search"
              type="search"
              placeholder="Npr. Ana ili Niš"
              value={search}
              onChange={(event) => setSearch(event.target.value)}
            />

            {loading ? (
              <p className="empty-state" role="status">
                Učitavanje programera...
              </p>
            ) : filteredDevelopers.length === 0 ? (
              <div className="empty-state">
                <h3>
                  {developers.length === 0
                    ? "Još nema programera"
                    : "Nema rezultata pretrage"}
                </h3>

                <p>
                  {developers.length === 0
                    ? "Prvog programera dodaj pomoću forme."
                    : "Pokušaj sa drugim imenom ili gradom."}
                </p>
              </div>
            ) : (
              <ul className="developer-list">
                {filteredDevelopers.map((developer) => (
                  <li className="developer-card" key={developer.id}>
                    <div className="developer-heading">
                      <div className="avatar" aria-hidden="true">
                        {developer.firstName.slice(0, 1)}
                        {developer.lastName.slice(0, 1)}
                      </div>

                      <div>
                        <h3>
                          {developer.firstName} {developer.lastName}
                        </h3>
                        {displayOptional(developer.city) && (
                          <p className="city">
                            {displayOptional(developer.city)}
                          </p>
                        )}
                      </div>
                    </div>

                    {displayOptional(developer.bio) && (
                      <p className="bio">
                        {displayOptional(developer.bio)}
                      </p>
                    )}

                    <div className="card-actions">
                      <button
                        type="button"
                        className="button secondary"
                        onClick={() => startEditing(developer)}
                        disabled={disabled}
                        aria-label={`Izmeni: ${developer.firstName} ${developer.lastName}`}
                      >
                        Izmeni
                      </button>

                      <button
                        type="button"
                        className="button danger"
                        onClick={() => handleDelete(developer)}
                        disabled={disabled}
                        aria-label={`Obriši: ${developer.firstName} ${developer.lastName}`}
                      >
                        Obriši
                      </button>
                    </div>
                  </li>
                ))}
              </ul>
            )}
          </section>

          <section
            className="panel form-panel"
            id="developer-form"
            aria-labelledby="form-title"
          >
            <h2 id="form-title">
              {editingId ? "Izmena programera" : "Novi programer"}
            </h2>

            <p className="form-description">
              Polja označena zvezdicom su obavezna.
            </p>

            <form onSubmit={handleSubmit}>
              <fieldset disabled={disabled}>
                <label htmlFor="firstName">Ime *</label>
                <input
                  id="firstName"
                  name="firstName"
                  value={form.firstName}
                  onChange={handleChange}
                  maxLength={100}
                  required
                />

                <label htmlFor="lastName">Prezime *</label>
                <input
                  id="lastName"
                  name="lastName"
                  value={form.lastName}
                  onChange={handleChange}
                  maxLength={100}
                  required
                />

                <label htmlFor="city">Grad</label>
                <input
                  id="city"
                  name="city"
                  value={form.city}
                  onChange={handleChange}
                  maxLength={100}
                />

                <label htmlFor="bio">Kratak opis</label>
                <textarea
                  id="bio"
                  name="bio"
                  value={form.bio}
                  onChange={handleChange}
                  maxLength={2000}
                  rows={5}
                />

                <div className="form-actions">
                  <button type="submit" className="button primary">
                    {busy
                      ? "Sačekaj..."
                      : editingId
                        ? "Sačuvaj izmene"
                        : "Dodaj programera"}
                  </button>

                  {editingId && (
                    <button
                      type="button"
                      className="button secondary"
                      onClick={resetForm}
                    >
                      Odustani
                    </button>
                  )}
                </div>
              </fieldset>
            </form>
          </section>
        </div>
      </main>
    </div>
  );
}

export default DevelopersPage;