// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Models;
using ExpenseTracker.Core.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Core.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService categoryService;

    public CategoriesController(ICategoryService categoryService) =>
        this.categoryService = categoryService;

    [HttpPost]
    public async ValueTask<ActionResult<Category>> PostCategoryAsync(Category category)
    {
        Category addedCategory =
            await this.categoryService.AddCategoryAsync(category);

        return Created($"/api/categories/{addedCategory.Id}", addedCategory);
    }

    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<Category>>> GetAllCategoriesAsync()
    {
        IQueryable<Category> categories =
            await this.categoryService.RetrieveAllCategoriesAsync();

        return Ok(categories);
    }

    [HttpGet("{categoryId}")]
    public async ValueTask<ActionResult<Category>> GetCategoryByIdAsync(Guid categoryId)
    {
        Category category =
            await this.categoryService.RetrieveCategoryByIdAsync(categoryId);

        return Ok(category);
    }

    [HttpPut]
    public async ValueTask<ActionResult<Category>> PutCategoryAsync(Category category)
    {
        Category modifiedCategory =
            await this.categoryService.ModifyCategoryAsync(category);

        return Ok(modifiedCategory);
    }

    [HttpDelete("{categoryId}")]
    public async ValueTask<ActionResult<Category>> DeleteCategoryByIdAsync(Guid categoryId)
    {
        Category deletedCategory =
            await this.categoryService.RemoveCategoryByIdAsync(categoryId);

        return Ok(deletedCategory);
    }
}
