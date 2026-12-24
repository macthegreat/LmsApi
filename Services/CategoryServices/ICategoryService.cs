using LmsApi.models;
using LmsApi.Dtos;
using LmsApi.Data;

namespace LmsApi.Services.CategoryServices;

public interface ICategoryService
{
    List<Category> GetAllCategory();
    Category? GetCategoryById(int id);
    Category CreateCategory (CategoryDto categoryDto);
    Category? UpdateCategory(int id, CategoryDto categoryDto);

}