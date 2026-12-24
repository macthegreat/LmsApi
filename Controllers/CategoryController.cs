using LmsApi.models;
using LmsApi.Data;
using LmsApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using LmsApi.Services.CategoryServices;

namespace LmsApi.Controller;

[ApiController]
[Route("v1/api[controller]")]

public class CategoryController(ICategoryService _categoryService) : ControllerBase
{
    [HttpGet()]
    public IActionResult GetAll()
    {
        var result = _categoryService.GetAllCategory();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var result = _categoryService.GetCategoryById(id);
        if(result == null)
        {
            return NotFound("category not found");
        }
        return Ok(result);
    }

    [HttpPost()]
    public IActionResult CreateNew([FromBody] CategoryDto categoryDto)
    {
        var newCategory = _categoryService.CreateCategory(categoryDto);
        return CreatedAtAction(nameof(GetById),new{id =newCategory.Id},newCategory);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateCategory(int id, CategoryDto categoryDto)
    {
        var result = _categoryService.UpdateCategory(id,categoryDto);
        if(result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }
}