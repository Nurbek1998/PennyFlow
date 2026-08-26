// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Models;
using ExpenseTracker.Core.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace ExpenseTracker.Core.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/expenses")]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService expenseService;

    public ExpensesController(IExpenseService expenseService) =>
        this.expenseService = expenseService;

    [HttpPost]
    public async ValueTask<ActionResult<Expense>> PostExpenseAsync(Expense expense)
    {
        Expense addedExpense =
            await this.expenseService.AddExpenseAsync(expense);

        return Created($"/api/expenses/{addedExpense.Id}", addedExpense);
    }

    [HttpGet]
    [EnableQuery]
    public async ValueTask<ActionResult<IQueryable<Expense>>> GetAllExpensesAsync()
    {
        IQueryable<Expense> expenses =
            await this.expenseService.RetrieveAllExpensesAsync();

        return Ok(expenses);
    }

    [HttpGet("{expenseId}")]
    public async ValueTask<ActionResult<Expense>> GetExpenseByIdAsync(Guid expenseId)
    {
        Expense expense =
            await this.expenseService.RetrieveExpenseByIdAsync(expenseId);

        return Ok(expense);
    }

    [HttpDelete("{expenseId}")]
    public async ValueTask<ActionResult<Expense>> DeleteExpenseByIdAsync(Guid expenseId)
    {
        Expense deletedExpense =
            await this.expenseService.RemoveExpenseByIdAsync(expenseId);

        return Ok(deletedExpense);
    }
}
