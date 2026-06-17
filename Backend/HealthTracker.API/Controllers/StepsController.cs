using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthTracker.API.Data;
using HealthTracker.API.DTOs;
using HealthTracker.API.Models;
using HealthTracker.API.Services;

namespace HealthTracker.API.Controllers
{
    [ApiController]
    [Route("api/steps")]
    public class StepsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ImprovementService _improvement;

        public StepsController(AppDbContext db, ImprovementService improvement)
        {
            _db = db;
            _improvement = improvement;
        }

        // GET /api/steps/today/{userId}
        [HttpGet("today/{userId}")]
        public async Task<IActionResult> GetToday(int userId)
        {
            var today = DateTime.UtcNow.Date;
            var log = await _db.StepLogs
                .Include(s => s.User)
                .Where(s => s.UserId == userId && s.LogDate.Date == today)
                .FirstOrDefaultAsync();

            int steps = log?.Steps ?? 0;
            int goal = 10000;

            return Ok(new ApiResponse<StepTodayDto>
            {
                Success = true,
                Data = new StepTodayDto
                {
                    Steps = steps,
                    DistanceKm = log?.DistanceKm ?? 0,
                    GoalSteps = goal,
                    ProgressPercent = Math.Min((double)steps / goal * 100, 100)
                }
            });
        }

        // GET /api/steps/history/{userId}
        [HttpGet("history/{userId}")]
        public async Task<IActionResult> GetHistory(int userId)
        {
            var from = DateTime.UtcNow.Date.AddDays(-30);
            var logs = await _db.StepLogs
                .Include(s => s.User)
                .Where(s => s.UserId == userId && s.LogDate >= from)
                .OrderByDescending(s => s.LogDate)
                .Take(14)
                .ToListAsync();

            var history = logs.Select(l => new StepHistoryDto
            {
                LogDate = l.LogDate,
                Steps = l.Steps,
                DistanceKm = l.DistanceKm,
                GoalMet = l.Steps >= 10000
            });

            return Ok(new ApiResponse<IEnumerable<StepHistoryDto>>
            {
                Success = true,
                Data = history
            });
        }

        // GET /api/steps/improvement/{userId}
        [HttpGet("improvement/{userId}")]
        public async Task<IActionResult> GetImprovement(int userId)
        {
            var from = DateTime.UtcNow.Date.AddDays(-14);
            var logs = await _db.StepLogs
                .Include(s => s.User)
                .Where(s => s.UserId == userId && s.LogDate >= from)
                .ToListAsync();

            var entries = logs.Select(l => (l.LogDate.Date, (double)l.Steps));
            var (thisWeek, lastWeek) = _improvement.GetWeekAverages(entries);
            var imp = _improvement.Calculate(thisWeek, lastWeek, higherIsBetter: true);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Improvement = imp
            });
        }

        // POST /api/steps/add
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddStepDto dto)
        {
            var today = DateTime.UtcNow.Date;
            var existing = await _db.StepLogs
                .FirstOrDefaultAsync(s => s.UserId == dto.UserId && s.LogDate.Date == today);

            if (existing != null)
            {
                existing.Steps += dto.Steps;
                existing.DistanceKm += Math.Round((decimal)(dto.Steps * 0.0008), 2);
            }
            else
            {
                _db.StepLogs.Add(new StepLog
                {
                    UserId = dto.UserId,
                    Steps = dto.Steps,
                    DistanceKm = Math.Round((decimal)(dto.Steps * 0.0008), 2),
                    LogDate = today
                });
            }

            await _db.SaveChangesAsync();
            return Ok(new ApiResponse<string> { Success = true, Message = "Step log saved." });
        }
    }
}
