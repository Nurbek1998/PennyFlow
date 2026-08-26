// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

namespace ExpenseTracker.Core.Api.Models;

public class DashboardSummary
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal NetBalance { get; set; }
    public decimal WeeklyIncome { get; set; }
    public decimal WeeklyExpense { get; set; }
    public List<Expense> RecentExpenses { get; set; }
    public List<CategoryBreakdown> ExpenseCategoryBreakdown { get; set; }
    public List<CategoryBreakdown> IncomeCategoryBreakdown { get; set; }
    public List<string> Insights { get; set; }
}
