namespace HealthTracker.API.DTOs
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string? Message { get; set; }
        public ImprovementDto? Improvement { get; set; }
    }

    public class ImprovementDto
    {
        public double Percentage { get; set; }
        public string Label { get; set; } = string.Empty;  // "+12%" or "-5%"
        public bool IsPositive { get; set; }
    }

    // Water DTOs
    public class WaterTodayDto
    {
        public decimal TotalMl { get; set; }
        public decimal GoalMl { get; set; } = 2500;
        public double ProgressPercent { get; set; }
    }

    public class WaterHistoryDto
    {
        public DateTime LogDate { get; set; }
        public decimal AmountMl { get; set; }
        public bool GoalMet { get; set; }
    }

    public class AddWaterDto
    {
        public int UserId { get; set; }
        public decimal AmountMl { get; set; }
    }

    // Calorie DTOs
    public class CalorieTodayDto
    {
        public decimal CaloriesConsumed { get; set; }
        public decimal CaloriesBurned { get; set; }
        public decimal NetCalories { get; set; }
        public decimal GoalCalories { get; set; } = 2000;
        public double ProgressPercent { get; set; }
    }

    public class CalorieHistoryDto
    {
        public DateTime LogDate { get; set; }
        public decimal CaloriesConsumed { get; set; }
        public decimal CaloriesBurned { get; set; }
        public decimal NetCalories { get; set; }
        public bool GoalMet { get; set; }
    }

    public class AddCalorieDto
    {
        public int UserId { get; set; }
        public decimal CaloriesConsumed { get; set; }
        public decimal CaloriesBurned { get; set; }
    }

    // Step DTOs
    public class StepTodayDto
    {
        public int Steps { get; set; }
        public decimal DistanceKm { get; set; }
        public int GoalSteps { get; set; } = 10000;
        public double ProgressPercent { get; set; }
    }

    public class StepHistoryDto
    {
        public DateTime LogDate { get; set; }
        public int Steps { get; set; }
        public decimal DistanceKm { get; set; }
        public bool GoalMet { get; set; }
    }

    public class AddStepDto
    {
        public int UserId { get; set; }
        public int Steps { get; set; }
    }

    // Combined daily summary DTO (joins water, steps, calories)
    public class DailySummaryDto
    {
        public DateTime Date { get; set; }
        public decimal TotalWaterMl { get; set; }
        public int Steps { get; set; }
        public decimal DistanceKm { get; set; }
        public decimal CaloriesConsumed { get; set; }
        public decimal CaloriesBurned { get; set; }
        public decimal NetCalories { get; set; }
    }
}
