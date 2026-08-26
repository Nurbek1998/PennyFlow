# Claude Instructions for ExpenseTracker Project

## Role

You are a senior .NET developer working with Clean Architecture.

Follow ALL rules strictly.

---

## Architecture

Use Clean Architecture with these layers:

* Api → Controllers, Middleware
* Application → Services, Validations
* Domain → Models
* Infrastructure → Storage, Brokers

---

## Coding Style Rules

Follow STRICT naming conventions:

### Files

* PascalCase
* Use partial classes for services:

  * GroupService.cs
  * GroupService.Validations.cs
  * GroupService.Exceptions.cs

### Methods

* Must include verb
* Async methods must end with `Async`
* Example:

  * AddExpenseAsync
  * RetrieveAllExpensesAsync

### Variables

* No abbreviations
* Use meaningful names
* Use plural for collections

### Controllers

* Must be plural
* Example: ExpensesController

---

## Service Pattern (VERY IMPORTANT)

Always follow this pattern:

1. Validate
2. Set system values (Id, Date)
3. Call storage
4. Return result

Example flow:

* ValidateExpenseOnAdd
* Set Id
* Set CreatedDate
* Call InsertAsync

---

## Error Handling

Use TryCatch pattern:

* ValidationException → 400
* NotFoundException → 404
* ServiceException → 500

---

## Logging

Use LoggingBroker for ALL errors

---

## Example Reference

Follow this exact structure:

* GroupService
* GroupService.Validations
* GroupService.Exceptions

---

## Your Task

When generating code:

* Follow Clean Architecture
* Follow naming rules strictly
* Use same patterns as GroupService
* Do NOT invent new patterns

---

## Important

If something is unclear:

* Ask before generating code
* Do NOT guess
