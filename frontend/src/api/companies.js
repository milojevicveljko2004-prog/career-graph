const apiUrl = (
  import.meta.env.VITE_API_URL || "http://localhost:5000"
).replace(/\/$/, "");

async function request(path, options = {}) {
  const response = await fetch(`${apiUrl}${path}`, options);

  if (!response.ok) {
    let message = `Zahtev nije uspeo (${response.status}).`;

    try {
      const problem = await response.json();

      if (problem.errors) {
        message = Object.values(problem.errors).flat().join(" ");
      } else {
        message = problem.detail || problem.title || message;
      }
    } catch {
      // Odgovor ne mora da sadrži JSON.
    }

    throw new Error(message);
  }

  if (response.status === 204) {
    return null;
  }

  return response.json();
}

export function getCompanies(signal) {
  return request("/api/companies", { signal });
}

export function createCompany(company) {
  return request("/api/companies", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(company),
  });
}

export function updateCompany(id, company) {
  return request(`/api/companies/${encodeURIComponent(id)}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(company),
  });
}

export function deleteCompany(id) {
  return request(`/api/companies/${encodeURIComponent(id)}`, {
    method: "DELETE",
  });
}