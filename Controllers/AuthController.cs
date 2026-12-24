using LmsApi.models;
using LmsApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using LmsApi.Services.UserServices;
using Microsoft.AspNetCore.Identity;
using LmsApi.Services.AuthServices;
using LmsApi.Data;


namespace LmsApi.Controller;

[ApiController]
[Route("v1/api/[controller]")]

public class AuthController(IUserService userService,IPasswordHasher<User> hasher,AuthService authService,LmsDbContext _context) : ControllerBase
{
    

    [HttpPost("Login")]
    public IActionResult Login(UserLoginDto userLoginDto)
    {
        var user = userService.FindByPhone(userLoginDto.PhoneNumber);
        Console.WriteLine(user.PasswordHash);
        Console.WriteLine(userLoginDto.Password);
        if(user == null)
        {
            return Unauthorized(new
            {
               message="invalid phone number" 
            });
        }
        
        var result = hasher.VerifyHashedPassword(user,user.PasswordHash,userLoginDto.Password);
        //user, user.PasswordHash, userLoginDto.Password 
        

        if(result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new
            {
                message="invalid credential"
            });

        }
        var accessToken = authService.CreateAccessToken(user);
        var response = new LoginResponseDto
        {
          AccessToken = accessToken,
          TokenType ="Bearer",
          ExpiresAtUtc =DateTime.UtcNow.AddMinutes(15)  
        };
        return Ok(response);
    }

}

    
    


