# Coding Patterns (STRICT ENTERPRISE MODE)

You MUST follow EVERYTHING in this file EXACTLY.

If ANY rule is broken → code is INVALID.

---

# 🔥 CORE PRINCIPLE

This project follows:

* Clean Architecture
* Service Pattern
* Broker Pattern
* Partial Class Pattern
* TryCatch Wrapper Pattern

You are NOT allowed to invent new patterns.

---


# 2.1 Methods Design Constraints
Async Suffix: Every single method that handles async computations (Task or ValueTask) must be postfixed with the Async token suffix.

Expression Bodies (Fat Arrow): Any method containing exactly one statement execution must use expression bodies (=>).

Line Margin Constraints: Code statements extending past a maximum absolute boundary layout of 120 characters must break after equal signs or parameters with explicit sub-indentation configurations.

Fluent Expression Chaining: Force progressive indentation mapping when parsing or setting fluent syntax patterns (add an explicit extra tab level per chain link).

```csharp
// Multi-line Chaining Alignment Reference
dataCollection.Where(item => item.Id == searchId)
    .Select(item => item.Payload)
        .ToList();
```

---

# 🧱 PARTIAL CLASS (MANDATORY)

All services MUST be split into multiple files.

## REQUIRED STRUCTURE

Example:

* GroupService.cs
* GroupService.Validations.cs
* GroupService.Exceptions.cs

---

## WHY?

Separation of concerns:

* Main → business logic
* Validations → input validation
* Exceptions → error handling

---

# 🧱 SERVICE (MAIN FILE)

```csharp
public partial class GroupService : IGroupService
{
    private readonly IStorageBroker storageBroker;
    private readonly ISystemTypeBroker systemTypeBroker;
    private readonly ILoggingBroker loggingBroker;

    public GroupService(
        IStorageBroker storageBroker,
        ISystemTypeBroker systemTypeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.systemTypeBroker = systemTypeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<Group> AddGroupAsync(Group group) =>
        TryCatch(async () =>
        {
            ValidateGroupOnAdd(group);

            group.Id = this.systemTypeBroker.GetNewGuid();
            group.CreatedDate = this.systemTypeBroker.GetCurrentDateTimeOffSet();
            group.UpdatedDate = group.CreatedDate;
            group.Status = GroupStatus.Active;

            return await this.storageBroker.InsertAsync(group);
        });

    public ValueTask<IQueryable<Group>> RetrieveAllGroupsAsync() =>
        TryCatch(async () =>
        {
            return await this.storageBroker.SelectAllAsync<Group>();
        });
}
```

---

# 🧱 VALIDATIONS FILE

```csharp
public partial class GroupService
{
    private void ValidateGroupOnAdd(Group group)
    {
        ValidateGroupIsNotNull(group);

        Validate(
            (Rule: IsInvalid(group.Name), Parameter: nameof(Group.Name)),
            (Rule: IsInvalid(group.TenantId), Parameter: nameof(Group.TenantId))
        );
    }

    private void ValidateGroupId(Guid groupId) =>
        Validate((Rule: IsInvalid(groupId), Parameter: nameof(Group.Id)));

    private static void ValidateGroupIsNotNull(Group group)
    {
        if (group is null)
        {
            throw new ValidationException("Group is null.");
        }
    }

    private static void ValidateStorageGroup(Group maybeGroup, Guid groupId)
    {
        if (maybeGroup is null)
        {
            throw new NotFoundException(
                $"Group not found with id: {groupId}");
        }
    }

    private static dynamic IsInvalid(Guid id) => new
    {
        Condition = id == Guid.Empty,
        Message = "Id is required"
    };

    private static dynamic IsInvalid(string text) => new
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
```

---

# 🧱 EXCEPTIONS FILE (TRY-CATCH WRAPPER)

```csharp
public partial class GroupService
{
    private delegate ValueTask<Group> ReturningGroupFunction();
    private delegate ValueTask<IQueryable<Group>> ReturningGroupListFunction();

    private async ValueTask<Group> TryCatch(ReturningGroupFunction function)
    {
        try
        {
            return await function();
        }
        catch (ValidationException validationException)
        {
            this.loggingBroker.LogError(validationException);
            throw;
        }
        catch (NotFoundException notFoundException)
        {
            this.loggingBroker.LogError(notFoundException);
            throw;
        }
        catch (Exception exception)
        {
            this.loggingBroker.LogError(exception);
            throw new ServiceException(exception);
        }
    }

    private async ValueTask<IQueryable<Group>> TryCatch(ReturningGroupListFunction function)
    {
        try
        {
            return await function();
        }
        catch (Exception exception)
        {
            this.loggingBroker.LogError(exception);
            throw new ServiceException(exception);
        }
    }
}
```

---

# 🧱 CONTROLLER PATTERN

```csharp
[ApiController]
[Route("api/groups")]
public class GroupsController : ControllerBase
{
    private readonly IGroupService groupService;

    public GroupsController(IGroupService groupService) =>
        this.groupService = groupService;

    [HttpPost]
    public async ValueTask<ActionResult<Group>> PostGroupAsync(Group group)
    {
        Group addedGroup =
            await this.groupService.AddGroupAsync(group);

        return Created($"/api/groups/{addedGroup.Id}", addedGroup);
    }
}
```

---

# 🧱 BROKER PATTERN

## STORAGE BROKER

```csharp
public interface IStorageBroker
{
    Task<T> InsertAsync<T>(T entity) where T : class;
    Task<T> SelectByIdAsync<T>(Guid id) where T : class;
    Task<T> UpdateAsync<T>(T entity) where T : class;
    Task<T> DeleteAsync<T>(T entity) where T : class;
    Task<IQueryable<T>> SelectAllAsync<T>() where T : class;
}
```

---

## STORAGE IMPLEMENTATION

```csharp
public async Task<T> InsertAsync<T>(T entity) where T : class
{
    await this.Set<T>().AddAsync(entity);
    await this.SaveChangesAsync();
    return entity;
}
```

---

## SYSTEM TYPE BROKER

```csharp
public class SystemTypeBroker : ISystemTypeBroker
{
    public DateTimeOffset GetCurrentDateTimeOffSet() =>
        DateTimeOffset.UtcNow;

    public Guid GetNewGuid() =>
        Guid.NewGuid();
}
```

---

## LOGGING BROKER

```csharp
public void LogError(Exception exception) =>
    this.logger.LogError(exception.Message, exception);
```

---

# 🧱 MIDDLEWARE PATTERN

```csharp
public class GlobalErrorHandlingMiddleware
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await this.next(context);
        }
        catch (Exception exception)
        {
            this.logger.LogError(exception, exception.Message);

            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new
            {
                ErrorMessage = exception.Message
            });
        }
    }
}
```

---

# 🔥 FINAL RULES

You MUST:

* Use partial classes
* Use TryCatch wrapper
* Use brokers (NO direct EF usage)
* Validate before logic
* Log all exceptions

---

# 🚫 FORBIDDEN

❌ One file service
❌ No TryCatch
❌ Direct DbContext usage
❌ Logic inside controller
❌ Skipping validation

---

# 🎯 OUTPUT RULE

When generating code:

1. Create REAL files
2. Split into partial classes
3. Follow naming rules
4. Follow patterns EXACTLY

If not → your code is WRONG
