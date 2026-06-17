using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthTracker.API.Data;
using HealthTracker.API.Models;
using HealthTracker.API.DTOs;

namespace HealthTracker.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _db;

        public UserController(AppDbContext db)
        {
            _db = db;
        }

        // GET /api/users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _db.Users
                .Include(u => u.WaterLogs)
                .Include(u => u.CalorieLogs)
                .Include(u => u.StepLogs)
                .FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return NotFound(new ApiResponse<string> { Success = false, Message = "User not found." });

            return Ok(new ApiResponse<User> { Success = true, Data = user });
        }

        // GET /api/users/{id}/daily/{date:yyyy-MM-dd}
        [HttpGet("{id}/daily/{date}")]
        public async Task<IActionResult> GetDaily(int id, string date)
        {
            if (!DateTime.TryParse(date, out var parsed))
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Invalid date format. Use yyyy-MM-dd." });

            var target = parsed.Date;

            var water = await _db.WaterIntakeLogs.FirstOrDefaultAsync(w => w.UserId == id && w.LogDate.Date == target);
            var calorie = await _db.CalorieLogs.FirstOrDefaultAsync(c => c.UserId == id && c.LogDate.Date == target);
            var steps = await _db.StepLogs.FirstOrDefaultAsync(s => s.UserId == id && s.LogDate.Date == target);

            var summary = new DailySummaryDto
            {
                Date = target,
                TotalWaterMl = water?.AmountMl ?? 0,
                Steps = steps?.Steps ?? 0,
                DistanceKm = steps?.DistanceKm ?? 0,
                CaloriesConsumed = calorie?.CaloriesConsumed ?? 0,
                CaloriesBurned = calorie?.CaloriesBurned ?? 0,
                NetCalories = (calorie?.CaloriesConsumed ?? 0) - (calorie?.CaloriesBurned ?? 0)
            };

            return Ok(new ApiResponse<DailySummaryDto> { Success = true, Data = summary });
        }

        // POST /api/users
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return Ok(new ApiResponse<User> { Success = true, Data = user });
        }

        // GET /api/users
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _db.Users.ToListAsync();
            return Ok(new ApiResponse<List<User>> { Success = true, Data = users });
        }
    }
}
