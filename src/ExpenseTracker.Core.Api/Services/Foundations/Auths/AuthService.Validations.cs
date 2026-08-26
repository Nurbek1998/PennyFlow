// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Exceptions;
using ExpenseTracker.Core.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Core.Api.Services.Foundations.Auths;

public partial class AuthService
{
    private static void ValidateApplicationUserOnRegister(
        ApplicationUser applicationUser,
        string password)
    {
        ValidateApplicationUserIsNotNull(applicationUser);

        Validate(
            (Rule: IsInvalid(applicationUser.Email), Parameter: nameof(ApplicationUser.Email)),
            (Rule: IsInvalidEmail(applicationUser.Email), Parameter: nameof(ApplicationUser.Email)),
            (Rule: IsInvalid(applicationUser.FirstName), Parameter: nameof(ApplicationUser.FirstName)),
            (Rule: IsInvalid(applicationUser.LastName), Parameter: nameof(ApplicationUser.LastName)),
            (Rule: IsInvalid(password), Parameter: "Password"),
            (Rule: IsTooShort(password, 8), Parameter: "Password"));
    }

    private static void ValidateApplicationUserIsNotNull(ApplicationUser applicationUser)
    {
        if (applicationUser is null)
            throw new ValidationException("ApplicationUser is null.");
    }

    private static void ValidateIdentityResult(IdentityResult identityResult)
    {
        if (identityResult.Succeeded is false)
        {
            var validationException =
                new ValidationException("ApplicationUser is invalid.");

            foreach (IdentityError identityError in identityResult.Errors)
            {
                validationException.UpsertDataList(
                    key: MapIdentityErrorCode(identityError.Code),
                    value: identityError.Description);
            }

            validationException.ThrowIfContainsErrors();
        }
    }

    private static dynamic IsInvalid(string text) => new
    {
        Condition = string.IsNullOrWhiteSpace(text),
        Message = "Text is required."
    };

    private static dynamic IsInvalidEmail(string email) => new
    {
        Condition =
            string.IsNullOrWhiteSpace(email) is false &&
            email.Contains('@') is false,
        Message = "Email is invalid."
    };

    private static dynamic IsTooShort(string text, int minimumLength) => new
    {
        Condition =
            string.IsNullOrWhiteSpace(text) is false &&
            text.Trim().Length < minimumLength,
        Message = $"Text must be at least {minimumLength} characters."
    };

    private static dynamic IsAlreadySet(Guid id) => new
    {
        Condition = id != Guid.Empty,
        Message = "Value must not be provided by the client."
    };

    private static dynamic IsAlreadySet(DateTimeOffset date) => new
    {
        Condition = date != default,
        Message = "Value must not be provided by the client."
    };

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var validationException =
            new ValidationException("ApplicationUser is invalid.");

        foreach ((dynamic rule, string parameter) in validations)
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

    private static string MapIdentityErrorCode(string identityErrorCode) =>
        identityErrorCode switch
        {
            "DuplicateEmail" => nameof(ApplicationUser.Email),
            "InvalidEmail" => nameof(ApplicationUser.Email),
            "DuplicateUserName" => nameof(ApplicationUser.UserName),
            "InvalidUserName" => nameof(ApplicationUser.UserName),
            "PasswordTooShort" => "Password",
            "PasswordRequiresDigit" => "Password",
            "PasswordRequiresUpper" => "Password",
            "PasswordRequiresLower" => "Password",
            "PasswordRequiresNonAlphanumeric" => "Password",
            _ => identityErrorCode
        };
}
