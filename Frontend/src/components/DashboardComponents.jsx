// StatCard - big number display
export function StatCard({ label, value, unit, progress, goal, color }) {
  return (
    <div className="stat-card" style={{ borderTop: `4px solid ${color}` }}>
      <p className="stat-label">{label}</p>
      <h2 className="stat-value">
        {value} <span className="stat-unit">{unit}</span>
      </h2>
      <div className="progress-bar-bg">
        <div
          className="progress-bar-fill"
          style={{ width: `${Math.min(progress, 100)}%`, background: color }}
        />
      </div>
      <p className="progress-text">{Math.round(progress)}% of {goal} {unit} goal</p>
    </div>
  );
}

// ImprovementBadge
export function ImprovementBadge({ improvement }) {
  if (!improvement) return null;
  const color = improvement.isPositive ? "#22c55e" : "#ef4444";
  return (
    <div className="badge" style={{ background: color + "20", color, border: `1px solid ${color}` }}>
      {improvement.isPositive ? "📈" : "📉"} {improvement.label}
    </div>
  );
}

// HistoryTable
export function HistoryTable({ rows, columns }) {
  return (
    <div className="table-wrap">
      <table className="history-table">
        <thead>
          <tr>{columns.map(c => <th key={c}>{c}</th>)}</tr>
        </thead>
        <tbody>
          {rows.map((row, i) => (
            <tr key={i} className={row.goalMet ? "row-green" : "row-red"}>
              {row.cells.map((cell, j) => <td key={j}>{cell}</td>)}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

// AddEntryForm
export function AddEntryForm({ fields, onSubmit, loading }) {
  return (
    <form className="add-form" onSubmit={onSubmit}>
      {fields.map(f => (
        <div key={f.name} className="form-group">
          <label>{f.label}</label>
          <input
            type="number"
            name={f.name}
            placeholder={f.placeholder}
            min={0}
            required
          />
        </div>
      ))}
      <button type="submit" disabled={loading}>
        {loading ? "Saving..." : "Log Entry"}
      </button>
    </form>
  );
}
