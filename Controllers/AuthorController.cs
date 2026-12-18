using LmsApi.Dtos;
using LmsApi.Services.AuthorServices;
using Microsoft.AspNetCore.Mvc;

namespace LmsApi.Controller.AuthorController;

[ApiController]
[Route("v1/api/[controller]")]

public class AuthorController(IAuthorService _authorService) : ControllerBase
{
    
    [HttpGet()]
    public IActionResult GetAllAuthor()
    {
        var result = _authorService.GetAllAuthorAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var result = _authorService.GetAuthorByIdAsync(id);
        if (result == null)
        {
            return NotFound("the requested Author is not found");
    
        }
        return Ok(result);

    }

    [HttpPost()]
    public IActionResult CreateNew(CreateAuthorDto createAuthorDto)
    {
        var result = _authorService.CreateNewAuthorAsync(createAuthorDto);
        return CreatedAtAction(nameof(GetById),new{id=result.Id},result);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id,CreateAuthorDto createAuthorDto)
    {
        var result =_authorService.UpdateAuthorAsync(id,createAuthorDto);
        return Ok(result);

    }

    [HttpDelete]
    public IActionResult Delete(int id)
    {
        var deleted = _authorService.DeleteAuthor(id);
        if(deleted == false)
        {
            return NotFound();
        }
        return NoContent();
    }


}