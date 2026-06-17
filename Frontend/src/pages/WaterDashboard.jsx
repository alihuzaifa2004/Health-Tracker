import { useState, useEffect } from "react";
import { get, post } from "../services/api";
import { StatCard, ImprovementBadge, HistoryTable, AddEntryForm } from "../components/DashboardComponents";

export default function WaterDashboard({ userId }) {
  const [today, setToday] = useState(null);
  const [history, setHistory] = useState([]);
  const [improvement, setImprovement] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const fetchAll = async () => {
    try {
      const [t, h, imp] = await Promise.all([
        get(`/water/today/${userId}`),
        get(`/water/history/${userId}`),
        get(`/water/improvement/${userId}`),
      ]);
      setToday(t.data);
      setHistory(h.data || []);
      setImprovement(imp.improvement);
    } catch {
      setError("Cannot connect to API. Make sure backend is running on port 5000.");
    }
  };

  useEffect(() => { fetchAll(); }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    const amount = parseFloat(e.target.amountMl.value);
    await post("/water/add", { userId, amountMl: amount });
    e.target.reset();
    await fetchAll();
    setLoading(false);
  };

  const tableRows = history.slice(0, 10).map(h => ({
    goalMet: h.goalMet,
    cells: [
      new Date(h.logDate).toLocaleDateString(),
      `${h.amountMl} ml`,
      h.goalMet ? "✅ Met" : "❌ Not Met"
    ]
  }));

  return (
    <div className="dashboard">
      <div className="dashboard-header" style={{ color: "#00d4ff" }}>
        <h1>💧 Water Intake</h1>
        <p>{new Date().toDateString()}</p>
      </div>

      {error && <div className="error-msg">{error}</div>}
      <ImprovementBadge improvement={improvement} />

      {today && (
        <StatCard
          label="Today's Water Intake"
          value={today.totalMl}
          unit="ml"
          progress={today.progressPercent}
          goal={today.goalMl}
          color="#00d4ff"
        />
      )}

      <div className="section-title">Log Water</div>
      <AddEntryForm
        fields={[{ name: "amountMl", label: "Amount (ml)", placeholder: "e.g. 500" }]}
        onSubmit={handleSubmit}
        loading={loading}
      />

      <div className="section-title">Last 10 Days</div>
      <HistoryTable
        columns={["Date", "Amount", "Goal"]}
        rows={tableRows}
      />
    </div>
  );
}
