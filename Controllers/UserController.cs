using LmsApi.models;
using LmsApi.Dtos;
using LmsApi.Services.UserServices;
using LmsApi.Query;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace LmsApi.Controller;

[ApiController]
[Route("v1/api/[controller]")]

public class UserController : ControllerBase
{
    private readonly IUserService _UserService;
    public UserController(IUserService userService)
    {
        _UserService = userService;
    }
 
    [HttpGet()]
    public IActionResult GetAlluser([FromQuery] UserQuery query)
    {
        var result = _UserService.GetAllUser(query);
        return Ok(result);
        
    }
    [Authorize]
    [HttpGet("{id}")]
    public IActionResult GetUserById(int id)
    {
        var result = _UserService.GetUserById(id);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpPost()]
    public IActionResult CreatNewUser([FromBody] CreateUserDto createUserDto)
    { 

        var newUser = _UserService.CreateNewUser(createUserDto);
        return CreatedAtAction(nameof(GetUserById), new {id = newUser.Id},newUser);
    
    }
    [Authorize]
    [HttpPut("{id}")]
    public IActionResult UpdateUser(int id, UpdateUserDto updateUserDto)
    {
        var result = _UserService.UpdateUser(id,updateUserDto);
        return Ok(result);

    }
    [HttpPatch("{id}")]
    public IActionResult ActivateResult(int id,ActivateUser activateUser)
    {
        var result = _UserService.ActivateUser(id,activateUser);
        return Ok(result);
    }

    [HttpDelete]
    public ActionResult<string?> Deleteuser(int id)
    {
        var result = _UserService.DeleteUser(id);
        return result;

        
    }
}