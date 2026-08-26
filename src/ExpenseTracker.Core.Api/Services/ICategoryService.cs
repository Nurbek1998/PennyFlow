// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Models;

namespace ExpenseTracker.Core.Api.Services;

public interface ICategoryService
{
    ValueTask<Category> AddCategoryAsync(Category category);
    ValueTask<IQueryable<Category>> RetrieveAllCategoriesAsync();
    ValueTask<Category> RetrieveCategoryByIdAsync(Guid categoryId);
    ValueTask<Category> ModifyCategoryAsync(Category category);
    ValueTask<Category> RemoveCategoryByIdAsync(Guid categoryId);
}
