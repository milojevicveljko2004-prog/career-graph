import { useState } from "react";
import DevelopersPage from "./pages/DevelopersPage";
import CompaniesPage from "./pages/CompaniesPage";
import EmploymentsPage from "./pages/EmploymentsPage";

const pages = [
  { id: "developers", label: "Programeri" },
  { id: "companies", label: "Kompanije" },
  { id: "employments", label: "Angažmani" },
];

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
          {pages
            .filter((item) => item.id !== page)
            .map((item) => (
              <button
                key={item.id}
                type="button"
                className="nav-button"
                onClick={() => setPage(item.id)}
              >
                {item.label} →
              </button>
            ))}
        </nav>
      </header>

      {page === "developers" && <DevelopersPage />}
      {page === "companies" && <CompaniesPage />}
      {page === "employments" && <EmploymentsPage />}
    </div>
  );
}

export default App;