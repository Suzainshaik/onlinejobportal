using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitmentPortal.Persistence.Interfaces;

namespace RecruitmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "SuperAdmin")]
    public class AuditLogsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        public AuditLogsController(IUnitOfWork uow) => _uow = uow;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var logs = await _uow.AuditLogs.GetAllAsync();
            return Ok(logs);
        }
    }
}
