import { useState, useEffect } from "react";
import { get, post } from "../services/api";
import { StatCard, ImprovementBadge, HistoryTable, AddEntryForm } from "../components/DashboardComponents";

export default function CalorieDashboard({ userId }) {
  const [today, setToday] = useState(null);
  const [history, setHistory] = useState([]);
  const [improvement, setImprovement] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const fetchAll = async () => {
    try {
      const [t, h, imp] = await Promise.all([
        get(`/calories/today/${userId}`),
        get(`/calories/history/${userId}`),
        get(`/calories/improvement/${userId}`),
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
    await post("/calories/add", {
      userId,
      caloriesConsumed: parseFloat(e.target.caloriesConsumed.value),
      caloriesBurned: parseFloat(e.target.caloriesBurned.value),
    });
    e.target.reset();
    await fetchAll();
    setLoading(false);
  };

  const tableRows = history.slice(0, 10).map(h => ({
    goalMet: h.goalMet,
    cells: [
      new Date(h.logDate).toLocaleDateString(),
      `${h.caloriesConsumed} kcal`,
      `${h.caloriesBurned} burned`,
      `Net: ${h.netCalories}`,
      h.goalMet ? "✅ Met" : "❌ Over"
    ]
  }));

  return (
    <div className="dashboard">
      <div className="dashboard-header" style={{ color: "#ff6b6b" }}>
        <h1>🔥 Calories</h1>
        <p>{new Date().toDateString()}</p>
      </div>

      {error && <div className="error-msg">{error}</div>}
      <ImprovementBadge improvement={improvement} />

      {today && (
        <div className="cards-row">
          <StatCard
            label="Calories Consumed"
            value={today.caloriesConsumed}
            unit="kcal"
            progress={today.progressPercent}
            goal={today.goalCalories}
            color="#ff6b6b"
          />
          <StatCard
            label="Calories Burned"
            value={today.caloriesBurned}
            unit="kcal"
            progress={(today.caloriesBurned / 500) * 100}
            goal={500}
            color="#ffa500"
          />
        </div>
      )}

      <div className="section-title">Log Calories</div>
      <AddEntryForm
        fields={[
          { name: "caloriesConsumed", label: "Calories Consumed (kcal)", placeholder: "e.g. 450" },
          { name: "caloriesBurned", label: "Calories Burned (kcal)", placeholder: "e.g. 200" },
        ]}
        onSubmit={handleSubmit}
        loading={loading}
      />

      <div className="section-title">Last 10 Days</div>
      <HistoryTable
        columns={["Date", "Consumed", "Burned", "Net", "Goal"]}
        rows={tableRows}
      />
    </div>
  );
}
