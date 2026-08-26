// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Exceptions;
using ExpenseTracker.Core.Api.Models;

namespace ExpenseTracker.Core.Api.Services;

public partial class CategoryService
{
    private void ValidateCategoryOnAdd(Category category)
    {
        ValidateCategoryIsNotNull(category);

        Validate(
            (Rule: IsInvalid(category.Name), Parameter: nameof(Category.Name)),
            (Rule: IsInvalid(category.Color), Parameter: nameof(Category.Color)));
    }

    private void ValidateCategoryOnModify(Category category)
    {
        ValidateCategoryIsNotNull(category);

        Validate(
            (Rule: IsInvalid(category.Id), Parameter: nameof(Category.Id)),
            (Rule: IsInvalid(category.Name), Parameter: nameof(Category.Name)),
            (Rule: IsInvalid(category.Color), Parameter: nameof(Category.Color)));
    }

    private void ValidateCategoryId(Guid categoryId) =>
        Validate((Rule: IsInvalid(categoryId), Parameter: nameof(Category.Id)));

    private static void ValidateCategoryIsNotNull(Category category)
    {
        if (category is null)
            throw new ValidationException("Category is null.");
    }

    private static void ValidateStorageCategory(Category? maybeCategory, Guid categoryId)
    {
        if (maybeCategory is null)
            throw new NotFoundException($"Category not found with id: {categoryId}");
    }

    private static dynamic IsInvalid(Guid id) => new
    {
        Condition = id == Guid.Empty,
        Message = "Id is required"
    };

    private static dynamic IsInvalid(string? text) => new
    {
        Condition = string.IsNullOrWhiteSpace(text),
        Message = "Text is required"
    };

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var validationException = new ValidationException();

        foreach (var (rule, parameter) in validations)
        {
            if (rule.Condition)
            {
                validationException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        validationException.ThrowIfContainsErrors();
    }
}
