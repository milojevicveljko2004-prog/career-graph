import { useState } from "react";
import DevelopersPage from "./pages/DevelopersPage";
import CompaniesPage from "./pages/CompaniesPage";

function App() {
  const [page, setPage] = useState("developers");

  return (
    <div className="app">
      <header className="topbar">
        <button
          type="button"
          className="brand brand-button"
          onClick={() => setPage("developers")}
          aria-label="CareerGraph — programeri"
        >
          <span className="brand-icon" aria-hidden="true">
            CG
          </span>
          CareerGraph
        </button>

        <nav className="main-nav" aria-label="Glavna navigacija">
            {page === "developers" ? (
                <button
                type="button"
                className="nav-button"
                onClick={() => setPage("companies")}
                >
                Kompanije →
                </button>
            ) : (
                <button
                type="button"
                className="nav-button"
                onClick={() => setPage("developers")}
                >
                ← Programeri
                </button>
            )}
            </nav>
      </header>

      {page === "developers" ? (
        <DevelopersPage />
      ) : (
        <CompaniesPage />
      )}
    </div>
  );
}

export default App;