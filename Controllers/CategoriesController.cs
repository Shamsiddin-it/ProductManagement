using Microsoft.AspNetCore.Mvc;
using WebApi.Enities;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await categoryService.GetCategorysAsync();
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(Category category)
    {
        return await categoryService.AddCategoryAsync(category);
    }

    [HttpGet("{categoryId}")]
    public async Task<Response<Category>> GetCategorySubcategories(int categoryId)
    {
        return await categoryService.GetCategoryByIdAsync(categoryId);
    }
}
