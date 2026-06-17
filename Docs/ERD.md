# ERD — HealthTracker

Below is a simple ER diagram (Mermaid) showing the normalized schema and relationships.

```mermaid
erDiagram
    USER {
        int Id PK
        string Name
        string Email
        datetime CreatedAt
    }

    CALORIE_LOG {
        int Id PK
        int UserId FK
        decimal CaloriesConsumed
        decimal CaloriesBurned
        datetime LogDate
        datetime CreatedAt
    }

    STEP_LOG {
        int Id PK
        int UserId FK
        int Steps
        decimal DistanceKm
        datetime LogDate
        datetime CreatedAt
    }

    WATER_INTAKE_LOG {
        int Id PK
        int UserId FK
        decimal AmountMl
        datetime LogDate
        datetime CreatedAt
    }

    USER ||--o{ CALORIE_LOG : has
    USER ||--o{ STEP_LOG : has
    USER ||--o{ WATER_INTAKE_LOG : has
```

Notes:
- `Email` is indexed and unique.
- Logs have indexes on `(UserId, LogDate)` for efficient joins and lookups.
- Relationships use cascade delete so logs are removed when a user is deleted.

This diagram is intentionally simple; if you want a PNG/SVG export or a more detailed normalized model (e.g., a Date dimension or Measurement units table), I can generate that next.
