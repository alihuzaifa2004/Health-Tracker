# Health Tracker - Full Stack App
## C# ASP.NET Core + React

---

## PROJECT STRUCTURE
```
HealthTracker/
├── Backend/
│   └── HealthTracker.API/       ← C# ASP.NET Core Web API
└── Frontend/
    └── src/                     ← React (Vite)
```

---

## BACKEND SETUP (C# ASP.NET Core)

### Requirements
- .NET 8 SDK → https://dotnet.microsoft.com/download

### Run the Backend
```bash
cd Backend/HealthTracker.API

# Restore packages
dotnet restore

# Create EF Core migration (first time only)
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate

# Apply migration + seed data
dotnet ef database update

# Run the API
dotnet run
```

API will start at: **http://localhost:5000**
Swagger docs at: **http://localhost:5000/swagger**

### API Endpoints
| Method | URL | Description |
|--------|-----|-------------|
| GET | /api/water/today/1 | Today's water intake |
| GET | /api/water/history/1 | Last 14 days history |
| GET | /api/water/improvement/1 | Week over week % |
| POST | /api/water/add | Log water entry |
| GET | /api/calories/today/1 | Today's calories |
| GET | /api/calories/history/1 | Calorie history |
| GET | /api/calories/improvement/1 | Calorie improvement % |
| POST | /api/calories/add | Log calorie entry |
| GET | /api/steps/today/1 | Today's steps |
| GET | /api/steps/history/1 | Step history |
| GET | /api/steps/improvement/1 | Step improvement % |
| POST | /api/steps/add | Log step entry |

---

## FRONTEND SETUP (React)

### Requirements
- Node.js 18+ → https://nodejs.org

### Run the Frontend
```bash
cd Frontend

# Install dependencies
npm install

# Start dev server
npm run dev
```

Frontend will start at: **http://localhost:5173**

> ⚠️ Make sure backend is running first before opening frontend!

---

## DATABASE
- Uses **SQLite** (file: `healthtracker.db` in the API folder)
- Auto-created on first run
- Seeded with **30 days** of dummy data for User ID = 1

## SCHEMA & ERD

- See the Mermaid ER diagram at `Docs/ERD.md` for the normalized schema and relationships.
- To export the ERD to SVG (requires Node.js + `@mermaid-js/mermaid-cli`):

```bash
cd Frontend
# non-interactive (recommended)
npx --yes @mermaid-js/mermaid-cli -i ../Docs/ERD.mmd -o ../Docs/ERD.svg
# or use the npm script
npm run export:erd
```

If `npx` prompts to install packages or you see permission errors on Windows, run:

```bash
npm install --save-dev @mermaid-js/mermaid-cli
npm run export:erd
```

The ERD shows `Users` 1..* -> logs (`CalorieLog`, `StepLog`, `WaterIntakeLog`). Indexes were added on `(UserId, LogDate)` and `Users.Email` is unique.

---

## FEATURES
- 💧 Water Intake Dashboard — log ml, see progress, week improvement %
- 🔥 Calories Dashboard — log consumed + burned, net calories tracking
- 👟 Steps Dashboard — log steps, auto-calculate km distance
- 📊 History table for each (last 10 entries, color-coded)
- 📈 Week-over-week improvement badge (green = better, red = worse)
- All data persists in SQLite database

---

## DAILY GOALS
| Metric | Goal |
|--------|------|
| Water | 2500 ml |
| Calories | 2000 kcal |
| Steps | 10,000 |

## 👨‍🎓 Author
Ali Huzaifa , Arbaz Khan and his team
