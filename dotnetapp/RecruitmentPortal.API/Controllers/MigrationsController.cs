using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Hosting;
using RecruitmentPortal.Persistence;
using Microsoft.EntityFrameworkCore;

namespace RecruitmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MigrationsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IHostEnvironment _env;

        public MigrationsController(ApplicationDbContext db, IHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpPost("apply")]
        public IActionResult Apply()
        {
            // Only allow applying migrations in Development to avoid accidental production changes
            if (!_env.IsDevelopment()) return Forbid();

            _db.Database.Migrate();
            return Ok(new { applied = true });
        }
    }
}
