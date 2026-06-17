using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthTracker.API.Data;
using HealthTracker.API.DTOs;
using HealthTracker.API.Models;
using HealthTracker.API.Services;

namespace HealthTracker.API.Controllers
{
    [ApiController]
    [Route("api/water")]
    public class WaterController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ImprovementService _improvement;

        public WaterController(AppDbContext db, ImprovementService improvement)
        {
            _db = db;
            _improvement = improvement;
        }

        // GET /api/water/today/{userId}
        [HttpGet("today/{userId}")]
        public async Task<IActionResult> GetToday(int userId)
        {
            var today = DateTime.UtcNow.Date;
            var log = await _db.WaterIntakeLogs
                .Include(w => w.User)
                .Where(w => w.UserId == userId && w.LogDate.Date == today)
                .FirstOrDefaultAsync();

            decimal total = log?.AmountMl ?? 0;
            decimal goal = 2500;

            return Ok(new ApiResponse<WaterTodayDto>
            {
                Success = true,
                Data = new WaterTodayDto
                {
                    TotalMl = total,
                    GoalMl = goal,
                    ProgressPercent = Math.Min((double)(total / goal * 100), 100)
                }
            });
        }

        // GET /api/water/history/{userId}
        [HttpGet("history/{userId}")]
        public async Task<IActionResult> GetHistory(int userId)
        {
            var from = DateTime.UtcNow.Date.AddDays(-30);
            var logs = await _db.WaterIntakeLogs
                .Include(w => w.User)
                .Where(w => w.UserId == userId && w.LogDate >= from)
                .OrderByDescending(w => w.LogDate)
                .Take(14)
                .ToListAsync();

            var history = logs.Select(l => new WaterHistoryDto
            {
                LogDate = l.LogDate,
                AmountMl = l.AmountMl,
                GoalMet = l.AmountMl >= 2500
            });

            return Ok(new ApiResponse<IEnumerable<WaterHistoryDto>>
            {
                Success = true,
                Data = history
            });
        }

        // GET /api/water/improvement/{userId}
        [HttpGet("improvement/{userId}")]
        public async Task<IActionResult> GetImprovement(int userId)
        {
            var from = DateTime.UtcNow.Date.AddDays(-14);
            var logs = await _db.WaterIntakeLogs
                .Include(w => w.User)
                .Where(w => w.UserId == userId && w.LogDate >= from)
                .ToListAsync();

            var entries = logs.Select(l => (l.LogDate.Date, (double)l.AmountMl));
            var (thisWeek, lastWeek) = _improvement.GetWeekAverages(entries);
            var imp = _improvement.Calculate(thisWeek, lastWeek, higherIsBetter: true);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Improvement = imp
            });
        }

        // POST /api/water/add
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddWaterDto dto)
        {
            var today = DateTime.UtcNow.Date;
            var existing = await _db.WaterIntakeLogs
                .FirstOrDefaultAsync(w => w.UserId == dto.UserId && w.LogDate.Date == today);

            if (existing != null)
            {
                existing.AmountMl += dto.AmountMl;
            }
            else
            {
                _db.WaterIntakeLogs.Add(new WaterIntakeLog
                {
                    UserId = dto.UserId,
                    AmountMl = dto.AmountMl,
                    LogDate = today
                });
            }

            await _db.SaveChangesAsync();
            return Ok(new ApiResponse<string> { Success = true, Message = "Water log saved." });
        }
    }
}
