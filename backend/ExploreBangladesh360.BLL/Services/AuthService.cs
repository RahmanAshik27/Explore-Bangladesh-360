using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ExploreBangladesh360.BLL.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _configuration;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
    }

    // User registration
    public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto)
    {
        var existingUser = await _userManager
            .FindByEmailAsync(dto.Email);

        if (existingUser != null)
        {
            throw new InvalidOperationException(
                "Email is already registered.");
        }

        var user = new ApplicationUser
        {
            FullName = dto.FullName.Trim(),
            UserName = dto.Email.Trim(),
            Email = dto.Email.Trim(),
            PhoneNumber = dto.PhoneNumber,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager
            .CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ",
                result.Errors.Select(e => e.Description));

            throw new InvalidOperationException(errors);
        }

        // Every new user starts as a Tourist
        var roleResult = await _userManager
            .AddToRoleAsync(user, AppRoles.Tourist);

        if (!roleResult.Succeeded)
        {
            var deleteResult = await _userManager.DeleteAsync(user);

            if (!deleteResult.Succeeded)
            {
                throw new Exception(
                    "Registration cleanup failed.");
            }

            throw new InvalidOperationException(
                "Failed to assign user role.");
        }

        return await GenerateTokenAsync(user);
    }

    // User login
    public async Task<AuthResponseDTO> LoginAsync(LoginDTO dto)
    {
        var user = await _userManager
            .FindByEmailAsync(dto.Email.Trim());

        if (user == null || !user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        var result = await _signInManager
            .CheckPasswordSignInAsync(
                user,
                dto.Password,
                lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password, or account unavailable.");
        }

        return await GenerateTokenAsync(user);
    }

    // JWT token generation
    private async Task<AuthResponseDTO> GenerateTokenAsync(
        ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier, user.Id),

            new Claim(
                ClaimTypes.Name, user.FullName),

            new Claim(
                ClaimTypes.Email, user.Email ?? string.Empty),

            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var jwtKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "JWT key not found.");

        var key = new SymmetricSecurityKey(
            Convert.FromBase64String(jwtKey));

        var credentials = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);

        var expiryMinutes = _configuration
            .GetValue<int>("Jwt:ExpiryMinutes", 60);

        var expiresAt = DateTime.UtcNow
            .AddMinutes(expiryMinutes);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new AuthResponseDTO
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Roles = roles.ToList(),
            Token = new JwtSecurityTokenHandler()
                .WriteToken(token),
            ExpiresAt = expiresAt
        };
    }
}