using Aptitude_test.Models.domain_models;
using Aptitude_test.Models.DTO;
using Aptitude_test.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Aptitude_test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> userManager;
        private readonly AptitudeTestDbContext dbContext;
        private readonly IConfiguration configuration;

        public AuthController(UserManager<User> userManager, AptitudeTestDbContext dbContext, IConfiguration configuration)
        {
            this.userManager = userManager;
            this.dbContext = dbContext;
            this.configuration = configuration;
        }


        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            var user = new User
            {
                UserName = request.Email,
                Email = request.Email,
                Role = request.Role
            };

            var identityResult = await userManager.CreateAsync(user, request.Password);

            if (!identityResult.Succeeded)
            {
                return BadRequest(identityResult.Errors);
            }

            if (request.Role == UserRole.Candidate)
            {
                dbContext.CandidateProfiles.Add(new CandidateProfile
                {
                    UserId = user.Id,
                    Points = 0,
                    Level = CandidateLevel.Beginner,
                    Accuracy = 0
                });
            }
            else
            {
                dbContext.AdminProfiles.Add(new AdminProfile
                {
                    UserId = user.Id
                });
            }

            await dbContext.SaveChangesAsync();

            return Ok("User registered successfully");
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var user = await userManager.FindByEmailAsync(request.Email);

            if (user == null)
                return BadRequest("Invalid email");

            var isPasswordValid = await userManager.CheckPasswordAsync(user, request.Password);

            if (!isPasswordValid)
                return BadRequest("Invalid password");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: credentials
            );

            var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new LoginResponseDto { JwtToken = jwtToken });
        }
    }
}