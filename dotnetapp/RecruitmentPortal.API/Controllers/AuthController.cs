using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RecruitmentPortal.Domain.Entities;
using RecruitmentPortal.Domain.Enums;
using RecruitmentPortal.Persistence;

namespace RecruitmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(ApplicationDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _db.Users.AnyAsync(u => u.Username == model.Username || u.Email == model.Email))
                return BadRequest("User already exists");

            var requestedRole = string.IsNullOrWhiteSpace(model.Role) ? Roles.Candidate : model.Role;
            var isRecruiterRequest = requestedRole == Roles.Recruiter;

            var user = new User
            {
                UserId = Guid.NewGuid(),
                Username = model.Username,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = Roles.Candidate,
                PhoneNumber = string.Empty,
                IsActive = true
            };

            _db.Users.Add(user);
            if (isRecruiterRequest)
            {
                _db.RecruiterProfiles.Add(new RecruiterProfile
                {
                    RecruiterProfileId = Guid.NewGuid(),
                    UserId = user.UserId,
                    CompanyName = string.Empty,
                    CompanyWebsite = string.Empty,
                    Designation = string.Empty,
                    ApprovalStatus = RecruiterApprovalStatus.Pending
                });
            }

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                var inner = ex.InnerException?.Message ?? ex.Message;
                return BadRequest(new { error = "Database save failed", details = inner });
            }

            if (isRecruiterRequest)
                return Ok(new { message = "User registered. Recruiter accounts require admin approval before recruiter access is enabled." });

            return Ok(new { message = "User registered" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest model)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == model.Username || u.Email == model.Username);
            if (user == null) return Unauthorized("Invalid credentials");

            if (!BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash)) return Unauthorized("Invalid credentials");

            var profiles = await _db.RecruiterProfiles.Where(r => r.UserId == user.UserId).ToListAsync();
            if (profiles.Any(r => r.ApprovalStatus == RecruiterApprovalStatus.Pending))
                return Unauthorized("Recruiter registration pending admin approval.");

            var hasApprovedRecruiterProfile = profiles.Any(r => r.ApprovalStatus == RecruiterApprovalStatus.Approved);
            var hasAnyRecruiterProfile = profiles.Any();

            if (hasApprovedRecruiterProfile && user.Role != Roles.Recruiter)
            {
                user.Role = Roles.Recruiter;
                await _db.SaveChangesAsync();
            }

            if (!hasApprovedRecruiterProfile && hasAnyRecruiterProfile && user.Role == Roles.Recruiter)
            {
                user.Role = Roles.Candidate;
                await _db.SaveChangesAsync();
            }

            var token = GenerateJwtToken(user);

            // Create refresh token
            var refresh = new RefreshToken { RefreshTokenId = Guid.NewGuid(), UserId = user.UserId, Token = Guid.NewGuid().ToString(), ExpiryDate = DateTime.UtcNow.AddDays(7), IsRevoked = false };
            _db.RefreshTokens.Add(refresh);
            await _db.SaveChangesAsync();

            return Ok(new { token, refreshToken = refresh.Token });
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest model)
        {
            var refresh = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == model.RefreshToken);
            if (refresh == null || refresh.IsRevoked || refresh.ExpiryDate < DateTime.UtcNow) return Unauthorized();

            var user = await _db.Users.FindAsync(refresh.UserId);
            if (user == null) return Unauthorized();

            // rotate refresh token
            refresh.IsRevoked = true;
            var newRefresh = new RefreshToken { RefreshTokenId = Guid.NewGuid(), UserId = user.UserId, Token = Guid.NewGuid().ToString(), ExpiryDate = DateTime.UtcNow.AddDays(7), IsRevoked = false };
            _db.RefreshTokens.Add(newRefresh);
            await _db.SaveChangesAsync();

            var token = GenerateJwtToken(user);
            return Ok(new { token, refreshToken = newRefresh.Token });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshRequest model)
        {
            var refresh = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == model.RefreshToken);
            if (refresh != null)
            {
                refresh.IsRevoked = true;
                await _db.SaveChangesAsync();
            }
            return Ok();
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSection = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSection.GetValue<string>("Key")));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role ?? "Candidate")
            };

            var token = new JwtSecurityToken(
                issuer: jwtSection.GetValue<string>("Issuer"),
                audience: jwtSection.GetValue<string>("Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(jwtSection.GetValue<int>("DurationMinutes")),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public record RegisterRequest(string Username, string Email, string Password, string FirstName, string LastName, string? Role);
    public record LoginRequest(string Username, string Password);
    public record RefreshRequest(string RefreshToken);
}
