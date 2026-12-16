using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using WebBanHang.Models;
using WebBanHang.Models.Dtos;

namespace WebBanHang.Controllers.Api;

[ApiController]
[Route("api/auth")]
public class AuthApiController(
    UserManager<ApplicationUser> userManager,
    IConfiguration configuration) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized(new { message = "Email hoặc mật khẩu không đúng" });

        var roles = await userManager.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? string.Empty)
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var keyStr = configuration["Jwt:Key"] ?? "WebBanHang_SuperSecret_JWT_Key_2026_Min32Chars!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddHours(6);

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"] ?? "WebBanHang",
            audience: configuration["Jwt:Audience"] ?? "WebBanHangClient",
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return Ok(new LoginResponseDto(
            new JwtSecurityTokenHandler().WriteToken(token),
            expires,
            user.Email ?? string.Empty,
            roles));
    }
}
