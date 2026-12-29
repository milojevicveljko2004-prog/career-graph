import { useEffect, useState } from "react";

const apiUrl = import.meta.env.VITE_API_URL;

function App() {
  const [message, setMessage] = useState("Proveravam konekciju...");

  useEffect(() => {
    const controller = new AbortController();

    async function checkConnection() {
      try {
        const response = await fetch(`${apiUrl}/api/health`, {
          signal: controller.signal,
        });

        if (!response.ok) {
          throw new Error("API provera nije uspela.");
        }

        const data = await response.json();

        setMessage(
          data.connected
            ? "Frontend, backend i Neo4j su povezani."
            : "Konekcija sa bazom nije uspostavljena."
        );
      } catch (error) {
        if (error.name !== "AbortError") {
          setMessage("Konekcija nije uspela. Proveri backend i bazu.");
        }
      }
    }

    checkConnection();

    return () => controller.abort();
  }, []);

  return (
    <main style={{ padding: "32px", fontFamily: "Arial, sans-serif" }}>
      <h1>CareerGraph</h1>
      <p>Analiza karijera programera i profesionalnih veza.</p>
      <p>{message}</p>
    </main>
  );
}

export default App;