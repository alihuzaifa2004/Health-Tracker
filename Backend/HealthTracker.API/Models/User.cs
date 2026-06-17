namespace HealthTracker.API.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<WaterIntakeLog> WaterLogs { get; set; } = new List<WaterIntakeLog>();
        public ICollection<CalorieLog> CalorieLogs { get; set; } = new List<CalorieLog>();
        public ICollection<StepLog> StepLogs { get; set; } = new List<StepLog>();
    }
}
