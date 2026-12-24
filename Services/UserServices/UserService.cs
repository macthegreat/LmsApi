using LmsApi.models;
using LmsApi.Dtos;
using LmsApi.Data;
using LmsApi.Query;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;


namespace LmsApi.Services.UserServices;

public class UserService : IUserService
{
    
    private readonly LmsDbContext _context;
    private readonly IPasswordHasher<User> _hasher;
    public UserService(LmsDbContext lmsDbContext , IPasswordHasher<User> passwordHasher)
    {
        _context = lmsDbContext;
        _hasher = passwordHasher;
         
    }

    public List<User> GetAllUser(UserQuery query)
    {
        var result =_context.Users
        .Where(u => u.IsActive ==true)
        .Where(u => query.PhoneNumber == null || u.PhoneNumber == query.PhoneNumber )
        .Where(u => query.Email == null || u.Email ==query.Email)
        .Where(u => query.UserRole ==null || u.UserRole==query.UserRole)
        .Skip((1-query.Page)*query.PageSize)
        .Take(query.PageSize)
        .ToList();

        return result;
    }
    public User? GetUserById(int id)
    {
        var result = _context.Users.FirstOrDefault(u => u.Id ==id);
        return result;
    }

    public User CreateNewUser(CreateUserDto createUserDto)
    {
        var newUser = new User
        {
          FullName=createUserDto.FullName,
          Email =createUserDto.Email,
          PhoneNumber=createUserDto.PhoneNumber,
          //PasswordHash=createUserDto.Password,
          UserRole =createUserDto.UserRole
        };
        newUser.PasswordHash = _hasher.HashPassword(newUser,createUserDto.Password);

        _context.Add(newUser);
        _context.SaveChanges();
        return newUser;
    }

    public User? FindByPhone(string PhoneNumber)
    {
       var result = _context.Users.FirstOrDefault(u =>u.PhoneNumber == PhoneNumber);
       
       return result; 
    }

    public User? UpdateUser(int id, UpdateUserDto updateUserDto)
    {
        var existinguser =_context.Users.Find(id);
        if(existinguser == null)
        {
            return null;
        }
        existinguser.FullName=updateUserDto.FullName;
        existinguser.Email=updateUserDto.Email;
        existinguser.UserRole=updateUserDto.UserRole;

        _context.SaveChanges();
        return existinguser;
    }

    public User? ActivateUser(int id,ActivateUser activateUser)
    {
        var result = _context.Users.Find(id);
        if(result == null)
        {
            return null;
        }
        result.IsActive = true;
        return result;
    }
    public string? DeleteUser(int id)
    {
        var result = _context.Users.Find(id);
        if(result == null)
        {
            return "user don't exist";
        }
        if (result.IsActive == false)
        {
             return "user don't exist";
        }
        result.IsActive = false;
        return $"{result.FullName} is deleted";
       
    }
}