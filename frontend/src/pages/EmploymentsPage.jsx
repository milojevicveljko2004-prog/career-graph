import { useEffect, useState } from "react";
import { getDevelopers } from "../api/developers";
import { getCompanies } from "../api/companies";
import {
  getEmployments,
  createEmployment,
  updateEmployment,
  deleteEmployment,
} from "../api/employments";

const emptyForm = {
  developerId: "",
  companyId: "",
  position: "",
  startDate: "",
  endDate: "",
};

function formatDate(value) {
  if (!value) return "";

  const [year, month, day] = value.split("-");
  return `${day}.${month}.${year}.`;
}

function todayString() {
  const today = new Date();

  return [
    today.getFullYear(),
    String(today.getMonth() + 1).padStart(2, "0"),
    String(today.getDate()).padStart(2, "0"),
  ].join("-");
}

function employmentStatus(employment) {
  const today = todayString();

  if (employment.startDate > today) return "Planiran";

  if (employment.endDate && employment.endDate < today) {
    return "Završen";
  }

  return "Aktivan";
}

function EmploymentsPage() {
  const [employments, setEmployments] = useState([]);
  const [developers, setDevelopers] = useState([]);
  const [companies, setCompanies] = useState([]);

  const [form, setForm] = useState({ ...emptyForm });
  const [editingId, setEditingId] = useState(null);

  const [developerFilter, setDeveloperFilter] = useState("");
  const [companyFilter, setCompanyFilter] = useState("");
  const [search, setSearch] = useState("");

  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");

  async function loadData(signal) {
    setLoading(true);

    try {
      const [employmentData, developerData, companyData] =
        await Promise.all([
          getEmployments({}, signal),
          getDevelopers(signal),
          getCompanies(signal),
        ]);

      setEmployments(employmentData);
      setDevelopers(developerData);
      setCompanies(companyData);
    } catch (error) {
      if (error.name !== "AbortError") {
        setError(`Podaci nisu učitani. ${error.message}`);
      }
    } finally {
      if (!signal?.aborted) setLoading(false);
    }
  }

  useEffect(() => {
    const controller = new AbortController();

    loadData(controller.signal);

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

  function startEditing(employment) {
    setEditingId(employment.id);

    setForm({
      developerId: employment.developerId,
      companyId: employment.companyId,
      position: employment.position,
      startDate: employment.startDate,
      endDate: employment.endDate ?? "",
    });

    setError("");
    setNotice("");

    document.getElementById("employment-form")?.scrollIntoView({
      behavior: "smooth",
      block: "start",
    });

    document.getElementById("employment-developer")?.focus({
      preventScroll: true,
    });
  }

  async function handleSubmit(event) {
    event.preventDefault();

    setError("");
    setNotice("");

    const payload = {
      developerId: form.developerId,
      companyId: form.companyId,
      position: form.position.trim(),
      startDate: form.startDate,
      endDate: form.endDate || null,
    };

    if (
      !payload.developerId ||
      !payload.companyId ||
      !payload.position ||
      !payload.startDate
    ) {
      setError("Popunite sva obavezna polja.");
      return;
    }

    if (
      payload.endDate &&
      payload.endDate < payload.startDate
    ) {
      setError("Datum završetka ne može biti pre datuma početka.");
      return;
    }

    setBusy(true);

    try {
      if (editingId) {
        await updateEmployment(editingId, payload);
        setNotice("Angažman je izmenjen.");
      } else {
        await createEmployment(payload);
        setNotice("Angažman je dodat.");
      }

      resetForm();
      await loadData();
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  async function handleDelete(employment) {
    const confirmed = window.confirm(
      `Obrisati angažman: ${employment.developerName} — ${employment.companyName}?`
    );

    if (!confirmed) return;

    setError("");
    setNotice("");
    setBusy(true);

    try {
      await deleteEmployment(employment.id);

      if (editingId === employment.id) resetForm();

      setNotice("Angažman je obrisan.");
      await loadData();
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  async function handleRefresh() {
    setError("");
    setNotice("");
    await loadData();
  }

  const normalizedSearch = search.trim().toLocaleLowerCase("sr");

  const filteredEmployments = employments.filter((employment) => {
    const matchesDeveloper =
      !developerFilter ||
      employment.developerId === developerFilter;

    const matchesCompany =
      !companyFilter ||
      employment.companyId === companyFilter;

    const text = [
      employment.developerName,
      employment.companyName,
      employment.position,
    ].join(" ").toLocaleLowerCase("sr");

    return (
      matchesDeveloper &&
      matchesCompany &&
      text.includes(normalizedSearch)
    );
  });

  const disabled = loading || busy;
  const missingReferences =
    developers.length === 0 || companies.length === 0;

  return (
    <main className="container">
      <section className="page-heading">
        <div>
          <p className="eyebrow">Profesionalna mreža</p>
          <h1>Radni angažmani</h1>
          <p className="subtitle">
            Poveži programere sa kompanijama i prati tok njihove karijere.
          </p>
        </div>

        <div className="count">
          <strong>{loading ? "…" : employments.length}</strong>
          <span>Ukupno angažmana</span>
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
        <section className="panel" aria-labelledby="employments-title">
          <div className="panel-heading">
            <h2 id="employments-title">Lista angažmana</h2>

            <button
              type="button"
              className="button secondary"
              onClick={handleRefresh}
              disabled={disabled}
            >
              Osveži
            </button>
          </div>

          <label className="search-label" htmlFor="employment-search">
            Pretraga po programeru, kompaniji ili poziciji
          </label>

          <input
            id="employment-search"
            type="search"
            placeholder="Npr. Ana, NovaSoft ili Backend"
            value={search}
            onChange={(event) => setSearch(event.target.value)}
          />

          <div className="employment-filters">
            <div>
              <label htmlFor="developer-filter">Programer</label>
              <select
                id="developer-filter"
                value={developerFilter}
                onChange={(event) => setDeveloperFilter(event.target.value)}
              >
                <option value="">Svi programeri</option>

                {developers.map((developer) => (
                  <option key={developer.id} value={developer.id}>
                    {developer.firstName} {developer.lastName}
                    {` · ${developer.id.slice(0, 8)}`}
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label htmlFor="company-filter">Kompanija</label>
              <select
                id="company-filter"
                value={companyFilter}
                onChange={(event) => setCompanyFilter(event.target.value)}
              >
                <option value="">Sve kompanije</option>

                {companies.map((company) => (
                  <option key={company.id} value={company.id}>
                    {company.name}
                    {` · ${company.id.slice(0, 8)}`}
                  </option>
                ))}
              </select>
            </div>
          </div>

          {loading ? (
            <p className="empty-state" role="status">
              Učitavanje angažmana...
            </p>
          ) : filteredEmployments.length === 0 ? (
            <div className="empty-state">
              <h3>
                {employments.length === 0
                  ? "Još nema angažmana"
                  : "Nema odgovarajućih angažmana"}
              </h3>

              <p>
                {employments.length === 0
                  ? "Izaberi programera i kompaniju u formi za dodavanje."
                  : "Promeni filtere ili tekst pretrage."}
              </p>
            </div>
          ) : (
            <ul className="developer-list">
              {filteredEmployments.map((employment) => {
                const status = employmentStatus(employment);

                return (
                  <li className="developer-card" key={employment.id}>
                    <div className="employment-card-heading">
                      <div>
                        <h3>{employment.developerName}</h3>
                        <p className="employment-company">
                          {employment.companyName}
                        </p>
                      </div>

                      <span
                        className={`employment-status ${
                          status === "Aktivan"
                            ? "status-active"
                            : status === "Planiran"
                              ? "status-planned"
                              : "status-ended"
                        }`}
                      >
                        {status}
                      </span>
                    </div>

                    <p className="employment-position">
                      {employment.position}
                    </p>

                    <p className="employment-period">
                      {formatDate(employment.startDate)}
                      {" — "}
                      {employment.endDate
                        ? formatDate(employment.endDate)
                        : "Bez datuma završetka"}
                    </p>

                    <div className="card-actions">
                      <button
                        type="button"
                        className="button secondary"
                        onClick={() => startEditing(employment)}
                        disabled={disabled}
                        aria-label={`Izmeni angažman: ${employment.developerName}, ${employment.companyName}`}
                      >
                        Izmeni
                      </button>

                      <button
                        type="button"
                        className="button danger"
                        onClick={() => handleDelete(employment)}
                        disabled={disabled}
                        aria-label={`Obriši angažman: ${employment.developerName}, ${employment.companyName}`}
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
          id="employment-form"
          aria-labelledby="employment-form-title"
        >
          <h2 id="employment-form-title">
            {editingId ? "Izmena angažmana" : "Novi angažman"}
          </h2>

          <p className="form-description">
            Polja označena zvezdicom su obavezna.
            Prazan datum završetka znači da angažman nema određen kraj.
          </p>

          {!loading && missingReferences && (
            <p className="reference-notice">
              Za unos angažmana prvo dodaj najmanje jednog programera
              i jednu kompaniju.
            </p>
          )}

          <form onSubmit={handleSubmit}>
            <fieldset disabled={disabled || missingReferences}>
              <label htmlFor="employment-developer">Programer *</label>
              <select
                id="employment-developer"
                name="developerId"
                value={form.developerId}
                onChange={handleChange}
                required
              >
                <option value="">Izaberi programera</option>

                {developers.map((developer) => (
                  <option key={developer.id} value={developer.id}>
                    {developer.firstName} {developer.lastName}
                    {` · ${developer.id.slice(0, 8)}`}
                  </option>
                ))}
              </select>

              <label htmlFor="employment-company">Kompanija *</label>
              <select
                id="employment-company"
                name="companyId"
                value={form.companyId}
                onChange={handleChange}
                required
              >
                <option value="">Izaberi kompaniju</option>

                {companies.map((company) => (
                  <option key={company.id} value={company.id}>
                    {company.name}
                    {` · ${company.id.slice(0, 8)}`}
                  </option>
                ))}
              </select>

              <label htmlFor="employment-position">Pozicija *</label>
              <input
                id="employment-position"
                name="position"
                value={form.position}
                onChange={handleChange}
                maxLength={150}
                placeholder="Npr. Backend developer"
                required
              />

              <label htmlFor="employment-start">Datum početka *</label>
              <input
                id="employment-start"
                name="startDate"
                type="date"
                value={form.startDate}
                onChange={handleChange}
                required
              />

              <label htmlFor="employment-end">Datum završetka</label>
              <input
                id="employment-end"
                name="endDate"
                type="date"
                value={form.endDate}
                onChange={handleChange}
                min={form.startDate || undefined}
              />

              <div className="form-actions">
                <button type="submit" className="button primary">
                  {busy
                    ? "Sačekaj..."
                    : editingId
                      ? "Sačuvaj izmene"
                      : "Dodaj angažman"}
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

export default EmploymentsPage;