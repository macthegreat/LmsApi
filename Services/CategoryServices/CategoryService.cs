using LmsApi.models;
using LmsApi.Dtos;
using LmsApi.Data;

namespace LmsApi.Services.CategoryServices;

public class CategoryService(LmsDbContext context) : ICategoryService
{
    public List<Category> GetAllCategory()
    {
        var result = context.Categories.ToList();
        return result;
    }
    public Category? GetCategoryById(int id)
    {
        var result = context.Categories.Find(id);
        return result;
    }
    public Category CreateCategory(CategoryDto categoryDto)
    {
        var newCategory = new Category
        {
            Name =categoryDto.Name,
            Description =categoryDto.Description
        };
        context.Add(newCategory);
        context.SaveChanges();
        return newCategory;
    }
    public Category? UpdateCategory(int id,CategoryDto categoryDto)
    {
        var existingCategory = context.Categories.Find(id);
        if(existingCategory == null)
        {
            return null;
        }
        existingCategory.Name = categoryDto.Name;
        existingCategory.Description=categoryDto.Description;

        context.SaveChanges();
        return existingCategory;
    }
}