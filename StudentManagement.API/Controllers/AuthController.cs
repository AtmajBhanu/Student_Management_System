using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.Application.DTOs.Auth;
using StudentManagement.Infrastructure.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly JwtSettings _jwtSettings;
        private readonly IValidator<RegisterDto> _registerValidator;
        private readonly IValidator<LoginDto> _loginValidator;
        public AuthController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IOptions<JwtSettings> jwtSettings, IValidator<RegisterDto> registerValidator, IValidator<LoginDto> loginValidator)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtSettings = jwtSettings.Value;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;

        }

        // Register User
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            ValidationResult validation = await _registerValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(new { success = false, errors = validation.Errors.Select(e => e.ErrorMessage).ToArray() });

            var userExists = await _userManager.FindByEmailAsync(dto.Email);
            if (userExists != null)
                return BadRequest(new { success = false,errors = new[] {"User already exists!"}});

            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Mobile = dto.Mobile
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded) 
                return BadRequest(new { success = false, errors = result.Errors.Select(e => e.Description).ToArray()});

            var roleToAssign = string.IsNullOrWhiteSpace(dto.Role) ? "User" : dto.Role;
            if (!await _roleManager.RoleExistsAsync(roleToAssign))
                await _roleManager.CreateAsync(new IdentityRole(roleToAssign));
            await _userManager.AddToRoleAsync(user, roleToAssign);
            return Ok(new { success = true, message = "User registered successfully!"});

        }

        // Register Admin only

        [Authorize(Roles = "Admin")]
        [HttpPost("register-admin")]
        public async Task<IActionResult> RegisterAdmin([FromBody] RegisterDto dto)
        {
            ValidationResult validation = await _registerValidator.ValidateAsync(dto);
            if(!validation.IsValid)
                return BadRequest(new { success = false, errors = validation.Errors.Select(e => e.ErrorMessage).ToArray() });

            var userExists = await _userManager.FindByEmailAsync(dto.Email);
            if (userExists != null)
                return BadRequest(new { success = false, errors = new[] {"User Already exists!"}});
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Mobile = dto.Mobile
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded) 
                return BadRequest(new { success = false, errors = result.Errors.Select(e=>e.Description).ToArray()});

            // Ensure Admin role exists

            if (!await _roleManager.RoleExistsAsync("Admin"))
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            await _userManager.AddToRoleAsync(user, "Admin");

            return Ok(new { success = true, message = "Admin registered successfully!" });
        }

        // login 
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            ValidationResult validation = await _loginValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(new { success = false, errors = validation.Errors.Select(e => e.ErrorMessage).ToArray() });

            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                return Unauthorized(new { success = false, errors = new[] { "Invalid credentials." } });

            var roles = await _userManager.GetRolesAsync(user);
            var token = GenerateJwtToken(user, roles);
            return Ok(new
            {
                success = true,
                token,
                expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
                role = roles.FirstOrDefault() ?? "User"
            });
        }

        // jwt token generation
        private string GenerateJwtToken(ApplicationUser user, IList<string> roles)
        { 

            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            authClaims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var signingkey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
                claims: authClaims,
                signingCredentials: new SigningCredentials(signingkey,SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
            
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-area")]
        public IActionResult AdminArea()
        {
            return Ok(new { message = "Welcome, Admin! You have full access." });
        }
    }
}
