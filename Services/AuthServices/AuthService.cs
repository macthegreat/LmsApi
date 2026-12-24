using LmsApi.models;
using LmsApi.Dtos;
using LmsApi.Data;
using LmsApi.Configurations;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;


namespace LmsApi.Services.AuthServices;

public class AuthService
{
     private readonly JwtOptions _options;

     public AuthService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
       
    }

    public string CreateAccessToken(User user)
    {
        var claims = new[]{
            new Claim(JwtRegisteredClaimNames.Sub,
            user.Id.ToString()),

            new Claim(JwtRegisteredClaimNames.Jti,
            Guid.NewGuid().ToString()),
            
            new Claim(
                ClaimTypes.Name,
                user.FullName
            ),

            new Claim(
                ClaimTypes.Role,
                user.UserRole.ToString()
               
            )
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_options.SigningKey)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience:_options.Audience,
                claims:claims,
                expires:DateTime.UtcNow.AddMinutes(_options.AccessTokenMinute),
                signingCredentials: credentials
                
                
            );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}