import { useEffect, useState } from "react";
import { getHealthStatus } from "../api/healthService";
import "../assets/styles/HealthStatus.css";
import type { HealthCheck } from "../types/HealthCheck";

export default function HealthStatus() {
  const [availabilityPercent, setAvailabilityPercent] = useState(0);
  const [downtimePercent, setDowntimePercent] = useState(0);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [checks, setChecks] = useState<HealthCheck[]>([]);

  useEffect(() => {
    async function loadData() {
      try {
        setLoading(true);
        const data = await getHealthStatus(2); // poslednja 2 sata
        setChecks(
          data.Items.map((item) => ({
            time: new Date(item.CheckTimeUtc).toLocaleString(),
            status: item.Status,
            service: item.ServiceName,
          }))
        );
        setAvailabilityPercent(data.AvailabilityPercent);
        setDowntimePercent(data.UnavailabilityPercent);
      } catch (err) {
        console.error(err);
        setError("Greška pri učitavanju podataka");
      } finally {
        setLoading(false);
      }
    }

    loadData();
  }, []);

  if (loading) return <p>Učitavanje...</p>;
  if (error) return <p style={{ color: "red" }}>{error}</p>;

  return (
    <div className="health-status-container">
      <h2>Health Status</h2>
      <table className="health-table">
        <thead>
          <tr>
            <th>Datum / vreme</th>
            <th>Status</th>
            <th>Servis</th>
          </tr>
        </thead>
        <tbody>
          {checks.map((c, i) => (
            <tr key={i}>
              <td>{c.time}</td>
              <td className={c.status === "OK" ? "health-ok" : "health-not-ok"}>
                {c.status}
              </td>
              <td>{c.service}</td>
            </tr>
          ))}
        </tbody>
      </table>

      <div className="availability">
        <div>
          <p>Dostupnost</p>
          <span style={{ color: "lightgreen" }}>{availabilityPercent}%</span>
        </div>
        <div>
          <p>Nedostupnost</p>
          <span style={{ color: "red" }}>{downtimePercent}%</span>
        </div>
      </div>
    </div>
  );
}
