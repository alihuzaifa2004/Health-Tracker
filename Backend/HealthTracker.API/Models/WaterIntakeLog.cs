namespace HealthTracker.API.Models
{
    public class WaterIntakeLog
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal AmountMl { get; set; }
        public DateTime LogDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }
    }
}
