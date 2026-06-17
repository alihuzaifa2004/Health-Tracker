import { useState } from "react";
import WaterDashboard from "./pages/WaterDashboard";
import CalorieDashboard from "./pages/CalorieDashboard";
import StepsDashboard from "./pages/StepsDashboard";
import "./App.css";

export default function App() {
  const [active, setActive] = useState("water");

  return (
    <div className="app">
      <nav className="navbar">
        <div className="nav-brand">💪 HealthTracker</div>
        <div className="nav-links">
          <button className={active === "water" ? "active" : ""} onClick={() => setActive("water")}>💧 Water</button>
          <button className={active === "calories" ? "active" : ""} onClick={() => setActive("calories")}>🔥 Calories</button>
          <button className={active === "steps" ? "active" : ""} onClick={() => setActive("steps")}>👟 Steps</button>
        </div>
      </nav>

      <main className="main-content">
        {active === "water" && <WaterDashboard userId={1} />}
        {active === "calories" && <CalorieDashboard userId={1} />}
        {active === "steps" && <StepsDashboard userId={1} />}
      </main>
    </div>
  );
}
