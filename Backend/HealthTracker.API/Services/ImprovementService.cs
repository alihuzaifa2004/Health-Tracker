using HealthTracker.API.DTOs;

namespace HealthTracker.API.Services
{
    public class ImprovementService
    {
        public ImprovementDto Calculate(double thisWeekAvg, double lastWeekAvg, bool higherIsBetter = true)
        {
            if (lastWeekAvg == 0)
            {
                return new ImprovementDto { Percentage = 0, Label = "No data", IsPositive = false };
            }

            double change = ((thisWeekAvg - lastWeekAvg) / lastWeekAvg) * 100;
            bool isPositive = higherIsBetter ? change >= 0 : change <= 0;
            string sign = change >= 0 ? "+" : "";

            return new ImprovementDto
            {
                Percentage = Math.Round(change, 1),
                Label = $"{sign}{Math.Round(change, 1)}% vs last week",
                IsPositive = isPositive
            };
        }

        public (double thisWeek, double lastWeek) GetWeekAverages(IEnumerable<(DateTime date, double value)> entries)
        {
            var today = DateTime.UtcNow.Date;
            var thisMonday = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
            if (today.DayOfWeek == DayOfWeek.Sunday) thisMonday = today.AddDays(-6);

            var lastMonday = thisMonday.AddDays(-7);
            var lastSunday = thisMonday.AddDays(-1);

            var thisWeek = entries.Where(e => e.date >= thisMonday && e.date <= today).Select(e => e.value);
            var lastWeek = entries.Where(e => e.date >= lastMonday && e.date <= lastSunday).Select(e => e.value);

            return (
                thisWeek.Any() ? thisWeek.Average() : 0,
                lastWeek.Any() ? lastWeek.Average() : 0
            );
        }
    }
}
