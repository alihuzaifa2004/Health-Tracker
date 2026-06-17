namespace HealthTracker.API.Models
{
    public class CalorieLog
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal CaloriesConsumed { get; set; }
        public decimal CaloriesBurned { get; set; }
        public DateTime LogDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }
    }
}
