// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Brokers;
using ExpenseTracker.Core.Api.Brokers.Loggings;
using ExpenseTracker.Core.Api.Brokers.Storages;
using ExpenseTracker.Core.Api.Models;

namespace ExpenseTracker.Core.Api.Services;

public partial class CategoryService : ICategoryService
{
    private readonly IStorageBroker storageBroker;
    private readonly ISystemTypeBroker systemTypeBroker;
    private readonly ILoggingBroker loggingBroker;

    public CategoryService(
        IStorageBroker storageBroker,
        ISystemTypeBroker systemTypeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.systemTypeBroker = systemTypeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<Category> AddCategoryAsync(Category category) =>
        TryCatch(async () =>
        {
            ValidateCategoryOnAdd(category);
            category.Id = this.systemTypeBroker.GetNewGuid();

            return await this.storageBroker.InsertAsync(category);
        });

    public ValueTask<IQueryable<Category>> RetrieveAllCategoriesAsync() =>
        TryCatch(async () =>
            await this.storageBroker.SelectAllAsync<Category>());

    public ValueTask<Category> RetrieveCategoryByIdAsync(Guid categoryId) =>
        TryCatch(async () =>
        {
            ValidateCategoryId(categoryId);

            Category? maybeCategory =
                await this.storageBroker.SelectByIdAsync<Category>(categoryId);

            ValidateStorageCategory(maybeCategory, categoryId);

            return maybeCategory!;
        });

    public ValueTask<Category> ModifyCategoryAsync(Category category) =>
        TryCatch(async () =>
        {
            ValidateCategoryOnModify(category);

            Category? maybeCategory =
                await this.storageBroker.SelectByIdAsync<Category>(category.Id);

            ValidateStorageCategory(maybeCategory, category.Id);

            return await this.storageBroker.UpdateAsync(category);
        });

    public ValueTask<Category> RemoveCategoryByIdAsync(Guid categoryId) =>
        TryCatch(async () =>
        {
            ValidateCategoryId(categoryId);

            Category? maybeCategory =
                await this.storageBroker.SelectByIdAsync<Category>(categoryId);

            ValidateStorageCategory(maybeCategory, categoryId);

            return await this.storageBroker.DeleteAsync(maybeCategory!);
        });
}
