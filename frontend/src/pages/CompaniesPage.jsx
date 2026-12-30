import { useEffect, useState } from "react";
import {
  getCompanies,
  createCompany,
  updateCompany,
  deleteCompany,
} from "../api/companies";

const emptyForm = {
  name: "",
  city: "",
  industry: "",
  website: "",
};

function displayOptional(value) {
  if (
    !value?.trim() ||
    value.trim().toLowerCase() === "string"
  ) {
    return "";
  }

  return value.trim();
}

function getWebsiteUrl(value) {
  const text = displayOptional(value);

  if (!text) {
    return "";
  }

  try {
    const url = new URL(text);

    return url.protocol === "http:" || url.protocol === "https:"
      ? url.href
      : "";
  } catch {
    return "";
  }
}

function CompaniesPage() {
  const [companies, setCompanies] = useState([]);
  const [form, setForm] = useState({ ...emptyForm });
  const [editingId, setEditingId] = useState(null);
  const [search, setSearch] = useState("");

  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");

  async function loadCompanies(signal) {
    setLoading(true);

    try {
      const data = await getCompanies(signal);
      setCompanies(data);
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

    loadCompanies(controller.signal);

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

  function startEditing(company) {
    setEditingId(company.id);

    setForm({
      name: company.name,
      city: displayOptional(company.city),
      industry: displayOptional(company.industry),
      website: displayOptional(company.website),
    });

    setError("");
    setNotice("");

    document.getElementById("company-form")?.scrollIntoView({
      behavior: "smooth",
      block: "start",
    });

    document.getElementById("company-name")?.focus({
      preventScroll: true,
    });
  }

  async function handleSubmit(event) {
    event.preventDefault();

    setError("");
    setNotice("");

    const payload = {
      name: form.name.trim(),
      city: form.city.trim() || null,
      industry: form.industry.trim() || null,
      website: form.website.trim() || null,
    };

    if (!payload.name) {
      setError("Naziv kompanije je obavezan.");
      return;
    }

    if (payload.website && !getWebsiteUrl(payload.website)) {
      setError("Unesite ispravnu HTTP ili HTTPS adresu sajta.");
      return;
    }

    setBusy(true);

    try {
      if (editingId) {
        await updateCompany(editingId, payload);
        setNotice("Podaci kompanije su izmenjeni.");
      } else {
        await createCompany(payload);
        setNotice("Kompanija je dodata.");
      }

      resetForm();
      await loadCompanies();
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  async function handleDelete(company) {
    const confirmed = window.confirm(
      `Obrisati kompaniju „${company.name}”?`
    );

    if (!confirmed) {
      return;
    }

    setError("");
    setNotice("");
    setBusy(true);

    try {
      await deleteCompany(company.id);

      if (editingId === company.id) {
        resetForm();
      }

      setNotice("Kompanija je obrisana.");
      await loadCompanies();
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  async function handleRefresh() {
    setError("");
    setNotice("");
    await loadCompanies();
  }

  const normalizedSearch = search.trim().toLocaleLowerCase("sr");

  const filteredCompanies = companies.filter((company) => {
    const text = [
      company.name,
      displayOptional(company.city),
      displayOptional(company.industry),
    ].join(" ");

    return text.toLocaleLowerCase("sr").includes(normalizedSearch);
  });

  const disabled = loading || busy;

  return (
    <main className="container">
      <section className="page-heading">
        <div>
          <p className="eyebrow">Profesionalna mreža</p>
          <h1>Kompanije</h1>
          <p className="subtitle">
            Upravljaj kompanijama u kojima programeri grade karijeru.
          </p>
        </div>

        <div className="count">
          <strong>{loading ? "…" : companies.length}</strong>
          <span>Ukupno kompanija</span>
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
        <section className="panel" aria-labelledby="companies-list-title">
          <div className="panel-heading">
            <h2 id="companies-list-title">Lista kompanija</h2>

            <button
              type="button"
              className="button secondary"
              onClick={handleRefresh}
              disabled={disabled}
            >
              Osveži
            </button>
          </div>

          <label className="search-label" htmlFor="company-search">
            Pretraga po nazivu, gradu ili oblasti
          </label>

          <input
            id="company-search"
            type="search"
            placeholder="Npr. NovaSoft ili Niš"
            value={search}
            onChange={(event) => setSearch(event.target.value)}
          />

          {loading ? (
            <p className="empty-state" role="status">
              Učitavanje kompanija...
            </p>
          ) : filteredCompanies.length === 0 ? (
            <div className="empty-state">
              <h3>
                {companies.length === 0
                  ? "Još nema kompanija"
                  : "Nema rezultata pretrage"}
              </h3>

              <p>
                {companies.length === 0
                  ? "Prvu kompaniju dodaj pomoću forme."
                  : "Pokušaj sa drugim nazivom, gradom ili oblašću."}
              </p>
            </div>
          ) : (
            <ul className="developer-list">
              {filteredCompanies.map((company) => {
                const city = displayOptional(company.city);
                const industry = displayOptional(company.industry);
                const website = getWebsiteUrl(company.website);

                return (
                  <li className="developer-card" key={company.id}>
                    <div className="developer-heading">
                      <div
                        className="avatar company-avatar"
                        aria-hidden="true"
                      >
                        {company.name.slice(0, 2)}
                      </div>

                      <div>
                        <h3>{company.name}</h3>

                        {city && <p className="city">{city}</p>}
                      </div>
                    </div>

                    {(industry || website) && (
                      <div className="company-details">
                        {industry && (
                          <span className="industry-badge">
                            {industry}
                          </span>
                        )}

                        {website && (
                          <a
                            className="website-link"
                            href={website}
                            target="_blank"
                            rel="noopener noreferrer"
                          >
                            Poseti sajt ↗
                          </a>
                        )}
                      </div>
                    )}

                    <div className="card-actions company-actions">
                      <button
                        type="button"
                        className="button secondary"
                        onClick={() => startEditing(company)}
                        disabled={disabled}
                        aria-label={`Izmeni kompaniju: ${company.name}`}
                      >
                        Izmeni
                      </button>

                      <button
                        type="button"
                        className="button danger"
                        onClick={() => handleDelete(company)}
                        disabled={disabled}
                        aria-label={`Obriši kompaniju: ${company.name}`}
                      >
                        Obriši
                      </button>
                    </div>
                  </li>
                );
              })}
            </ul>
          )}
        </section>

        <section
          className="panel form-panel"
          id="company-form"
          aria-labelledby="company-form-title"
        >
          <h2 id="company-form-title">
            {editingId ? "Izmena kompanije" : "Nova kompanija"}
          </h2>

          <p className="form-description">
            Polje označeno zvezdicom je obavezno.
          </p>

          <form onSubmit={handleSubmit}>
            <fieldset disabled={disabled}>
              <label htmlFor="company-name">Naziv kompanije *</label>
              <input
                id="company-name"
                name="name"
                value={form.name}
                onChange={handleChange}
                maxLength={200}
                required
              />

              <label htmlFor="company-city">Grad</label>
              <input
                id="company-city"
                name="city"
                value={form.city}
                onChange={handleChange}
                maxLength={100}
              />

              <label htmlFor="company-industry">Oblast poslovanja</label>
              <input
                id="company-industry"
                name="industry"
                value={form.industry}
                onChange={handleChange}
                maxLength={150}
                placeholder="Npr. razvoj softvera"
              />

              <label htmlFor="company-website">Sajt kompanije</label>
              <input
                id="company-website"
                name="website"
                type="url"
                value={form.website}
                onChange={handleChange}
                maxLength={500}
                placeholder="https://example.com"
              />

              <div className="form-actions">
                <button type="submit" className="button primary">
                  {busy
                    ? "Sačekaj..."
                    : editingId
                      ? "Sačuvaj izmene"
                      : "Dodaj kompaniju"}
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
  );
}

export default CompaniesPage;