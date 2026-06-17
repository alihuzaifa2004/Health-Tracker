using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthTracker.API.Data;
using HealthTracker.API.DTOs;
using HealthTracker.API.Models;
using HealthTracker.API.Services;

namespace HealthTracker.API.Controllers
{
    [ApiController]
    [Route("api/calories")]
    public class CalorieController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ImprovementService _improvement;

        public CalorieController(AppDbContext db, ImprovementService improvement)
        {
            _db = db;
            _improvement = improvement;
        }

        // GET /api/calories/today/{userId}
        [HttpGet("today/{userId}")]
        public async Task<IActionResult> GetToday(int userId)
        {
            var today = DateTime.UtcNow.Date;
            var log = await _db.CalorieLogs
                .Include(c => c.User)
                .Where(c => c.UserId == userId && c.LogDate.Date == today)
                .FirstOrDefaultAsync();

            decimal consumed = log?.CaloriesConsumed ?? 0;
            decimal burned = log?.CaloriesBurned ?? 0;
            decimal net = consumed - burned;
            decimal goal = 2000;

            return Ok(new ApiResponse<CalorieTodayDto>
            {
                Success = true,
                Data = new CalorieTodayDto
                {
                    CaloriesConsumed = consumed,
                    CaloriesBurned = burned,
                    NetCalories = net,
                    GoalCalories = goal,
                    ProgressPercent = Math.Min((double)(consumed / goal * 100), 100)
                }
            });
        }

        // GET /api/calories/history/{userId}
        [HttpGet("history/{userId}")]
        public async Task<IActionResult> GetHistory(int userId)
        {
            var from = DateTime.UtcNow.Date.AddDays(-30);
            var logs = await _db.CalorieLogs
                .Include(c => c.User)
                .Where(c => c.UserId == userId && c.LogDate >= from)
                .OrderByDescending(c => c.LogDate)
                .Take(14)
                .ToListAsync();

            var history = logs.Select(l => new CalorieHistoryDto
            {
                LogDate = l.LogDate,
                CaloriesConsumed = l.CaloriesConsumed,
                CaloriesBurned = l.CaloriesBurned,
                NetCalories = l.CaloriesConsumed - l.CaloriesBurned,
                GoalMet = l.CaloriesConsumed <= 2000
            });

            return Ok(new ApiResponse<IEnumerable<CalorieHistoryDto>>
            {
                Success = true,
                Data = history
            });
        }

        // GET /api/calories/improvement/{userId}
        [HttpGet("improvement/{userId}")]
        public async Task<IActionResult> GetImprovement(int userId)
        {
            var from = DateTime.UtcNow.Date.AddDays(-14);
            var logs = await _db.CalorieLogs
                .Include(c => c.User)
                .Where(c => c.UserId == userId && c.LogDate >= from)
                .ToListAsync();

            var entries = logs.Select(l => (l.LogDate.Date, (double)(l.CaloriesConsumed - l.CaloriesBurned)));
            var (thisWeek, lastWeek) = _improvement.GetWeekAverages(entries);
            // For calories: lower net is better
            var imp = _improvement.Calculate(thisWeek, lastWeek, higherIsBetter: false);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Improvement = imp
            });
        }

        // POST /api/calories/add
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddCalorieDto dto)
        {
            var today = DateTime.UtcNow.Date;
            var existing = await _db.CalorieLogs
                .FirstOrDefaultAsync(c => c.UserId == dto.UserId && c.LogDate.Date == today);

            if (existing != null)
            {
                existing.CaloriesConsumed += dto.CaloriesConsumed;
                existing.CaloriesBurned += dto.CaloriesBurned;
            }
            else
            {
                _db.CalorieLogs.Add(new CalorieLog
                {
                    UserId = dto.UserId,
                    CaloriesConsumed = dto.CaloriesConsumed,
                    CaloriesBurned = dto.CaloriesBurned,
                    LogDate = today
                });
            }

            await _db.SaveChangesAsync();
            return Ok(new ApiResponse<string> { Success = true, Message = "Calorie log saved." });
        }
    }
}
