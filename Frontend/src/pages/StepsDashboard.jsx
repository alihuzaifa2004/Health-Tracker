import { useState, useEffect } from "react";
import { get, post } from "../services/api";
import { StatCard, ImprovementBadge, HistoryTable, AddEntryForm } from "../components/DashboardComponents";

export default function StepsDashboard({ userId }) {
  const [today, setToday] = useState(null);
  const [history, setHistory] = useState([]);
  const [improvement, setImprovement] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const fetchAll = async () => {
    try {
      const [t, h, imp] = await Promise.all([
        get(`/steps/today/${userId}`),
        get(`/steps/history/${userId}`),
        get(`/steps/improvement/${userId}`),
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
    await post("/steps/add", {
      userId,
      steps: parseInt(e.target.steps.value),
    });
    e.target.reset();
    await fetchAll();
    setLoading(false);
  };

  const tableRows = history.slice(0, 10).map(h => ({
    goalMet: h.goalMet,
    cells: [
      new Date(h.logDate).toLocaleDateString(),
      `${h.steps.toLocaleString()} steps`,
      `${h.distanceKm} km`,
      h.goalMet ? "✅ Met" : "❌ Not Met"
    ]
  }));

  return (
    <div className="dashboard">
      <div className="dashboard-header" style={{ color: "#00e676" }}>
        <h1>👟 Steps / Walk</h1>
        <p>{new Date().toDateString()}</p>
      </div>

      {error && <div className="error-msg">{error}</div>}
      <ImprovementBadge improvement={improvement} />

      {today && (
        <div className="cards-row">
          <StatCard
            label="Steps Today"
            value={today.steps.toLocaleString()}
            unit="steps"
            progress={today.progressPercent}
            goal={"10,000"}
            color="#00e676"
          />
          <StatCard
            label="Distance"
            value={today.distanceKm}
            unit="km"
            progress={(today.distanceKm / 8) * 100}
            goal={8}
            color="#69f0ae"
          />
        </div>
      )}

      <div className="section-title">Log Steps</div>
      <AddEntryForm
        fields={[{ name: "steps", label: "Steps Count", placeholder: "e.g. 3000" }]}
        onSubmit={handleSubmit}
        loading={loading}
      />

      <div className="section-title">Last 10 Days</div>
      <HistoryTable
        columns={["Date", "Steps", "Distance", "Goal"]}
        rows={tableRows}
      />
    </div>
  );
}
