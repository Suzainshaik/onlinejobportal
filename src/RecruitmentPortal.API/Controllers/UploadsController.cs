using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RecruitmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UploadsController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly string[] permittedExtensions = { ".pdf", ".doc", ".docx" };
        private const long FileSizeLimit = 5 * 1024 * 1024; // 5MB

        public UploadsController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [Authorize(Roles = "Candidate,SuperAdmin,Recruiter")]
        [HttpPost("resume")]
        [RequestSizeLimit(FileSizeLimit)]
        public async Task<IActionResult> UploadResume(IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("No file provided");
            if (file.Length > FileSizeLimit) return BadRequest("File too large");

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !permittedExtensions.Contains(ext)) return BadRequest("Invalid file type");

            var uploads = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", "resumes");
            var fileName = $"resume_{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploads, fileName);

            await using var stream = System.IO.File.Create(filePath);
            await file.CopyToAsync(stream);

            var publicPath = $"/uploads/resumes/{fileName}";
            return Ok(new { path = publicPath });
        }
    }
}
