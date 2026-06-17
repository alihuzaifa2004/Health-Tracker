namespace HealthTracker.API.Models
{
    public class StepLog
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int Steps { get; set; }
        public decimal DistanceKm { get; set; }
        public DateTime LogDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }
    }
}
