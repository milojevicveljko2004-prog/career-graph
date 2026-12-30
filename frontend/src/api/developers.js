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

export function getDevelopers(signal) {
  return request("/api/developers", { signal });
}

export function createDeveloper(developer) {
  return request("/api/developers", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(developer),
  });
}

export function updateDeveloper(id, developer) {
  return request(`/api/developers/${encodeURIComponent(id)}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(developer),
  });
}

export function deleteDeveloper(id) {
  return request(`/api/developers/${encodeURIComponent(id)}`, {
    method: "DELETE",
  });
}