const apiUrl = (
  import.meta.env.VITE_API_URL || "http://localhost:5000"
).replace(/\/$/, "");

async function request(path, options = {}) {
  const response = await fetch(`${apiUrl}${path}`, options);

  if (!response.ok) {
    let message = `Zahtev nije uspeo (${response.status}).`;

    try {
      const problem = await response.json();

      message = problem.errors
        ? Object.values(problem.errors).flat().join(" ")
        : problem.detail || problem.title || message;
    } catch {
      // Odgovor ne mora da sadrži JSON.
    }

    throw new Error(message);
  }

  return response.status === 204 ? null : response.json();
}

export function getEmployments(
  { developerId = "", companyId = "" } = {},
  signal
) {
  const parameters = new URLSearchParams();

  if (developerId) parameters.set("developerId", developerId);
  if (companyId) parameters.set("companyId", companyId);

  const query = parameters.toString();

  return request(`/api/employments${query ? `?${query}` : ""}`, {
    signal,
  });
}

export function createEmployment(employment) {
  return request("/api/employments", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(employment),
  });
}

export function updateEmployment(id, employment) {
  return request(`/api/employments/${encodeURIComponent(id)}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(employment),
  });
}

export function deleteEmployment(id) {
  return request(`/api/employments/${encodeURIComponent(id)}`, {
    method: "DELETE",
  });
}