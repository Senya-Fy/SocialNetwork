using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using SocialNetwork.Model;


namespace SocialNetwork.Repository;

public class JwtService
{
    private readonly IConfiguration _configuration;
    
    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateJwtToken(Account account)
    {
        var key = _configuration["Jwt:Key"];
        var issuer = _configuration["Jwt:Issuer"];
        var audience = _configuration["Jwt:Audience"];
        var expires = _configuration["Jwt:ExpireMinutes"];

        var securityKey = new SymmetricSecurityKey(Convert.FromBase64String(key!));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256); 

        // Use JWT short claim names so they match MapInboundClaims=false on the bearer middleware.
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, account.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, account.UserName ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.Email, account.Email ?? string.Empty)
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpireMinutes"])),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token); 
    }
    
}