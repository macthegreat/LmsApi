using LmsApi.Data;
using LmsApi.Dtos;
using LmsApi.models;
using LmsApi.Services.BookServices;
using LmsApi.Query;
using Microsoft.AspNetCore.Mvc;

namespace LmsApi.Controller.BookController;

[ApiController]
[Route("v1/api[controller]")]

public class BookController : ControllerBase
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet()]
    public IActionResult GetAllBook([FromQuery] BookQuery query)
    {
        var result = _bookService.GetAllBook(query);
        return Ok(result);
    }
    [HttpGet("{id}")]
    public IActionResult GetBookById(int id)
    {
        var result = _bookService.GetBookById(id);
        if(result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpPost()]
    public IActionResult CreateNewBook([FromBody] BookRequestDto bookRequestDto)
    {
        var result = _bookService.CreateNewBook(bookRequestDto);
        return CreatedAtAction(nameof(GetBookById),new{id = result.Id},result);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateBook(int id,BookUpdateDto bookUpdateDto)
    {
        var result = _bookService.UpdateBook(id,bookUpdateDto);
           
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        
         var deleted =_bookService.DeleteBook(id);
         if(deleted == false)
        {
            return NotFound();
        }
        return NoContent();
    }

}