// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Brokers;
using ExpenseTracker.Core.Api.Brokers.Identities;
using ExpenseTracker.Core.Api.Brokers.Loggings;
using ExpenseTracker.Core.Api.Brokers.Storages;
using ExpenseTracker.Core.Api.Models;

namespace ExpenseTracker.Core.Api.Services;

public partial class DashboardService : IDashboardService
{
    private readonly IStorageBroker storageBroker;
    private readonly ILoggingBroker loggingBroker;
    private readonly IIdentityBroker identityBroker;
    private readonly ISystemTypeBroker systemTypeBroker;

    public DashboardService(
        IStorageBroker storageBroker,
        ILoggingBroker loggingBroker,
        IIdentityBroker identityBroker,
        ISystemTypeBroker systemTypeBroker)
    {
        this.storageBroker = storageBroker;
        this.loggingBroker = loggingBroker;
        this.identityBroker = identityBroker;
        this.systemTypeBroker = systemTypeBroker;
    }

    public ValueTask<DashboardSummary> RetrieveDashboardSummaryAsync() =>
        TryCatch(async () =>
        {
            Guid currentUserId = await this.identityBroker.GetCurrentUserIdAsync();

            IQueryable<Expense> expenseQuery =
                await this.storageBroker.SelectAllAsync<Expense>();

            IQueryable<Category> categoryQuery =
                await this.storageBroker.SelectAllAsync<Category>();

            List<Expense> userExpenses = expenseQuery
                .Where(expense => expense.UserId == currentUserId)
                .ToList();

            List<Category> categories = categoryQuery.ToList();

            var expensesWithCategory = userExpenses
                .Join(
                    categories,
                    expense => expense.CategoryId,
                    category => category.Id,
                    (expense, category) => new { expense, category })
                .ToList();

            decimal totalIncome = expensesWithCategory
                .Where(x => x.category.Type == CategoryType.Income)
                    .Sum(x => x.expense.Amount);

            decimal totalExpense = expensesWithCategory
                .Where(x => x.category.Type == CategoryType.Expense)
                    .Sum(x => x.expense.Amount);

            List<Expense> recentExpenses = userExpenses
                .OrderByDescending(expense => expense.CreatedDate)
                    .Take(5)
                        .ToList();

            List<CategoryBreakdown> expenseCategoryBreakdown = expensesWithCategory
                .Where(x => x.category.Type == CategoryType.Expense)
                .GroupBy(x => x.category.Id)
                    .Select(group => new CategoryBreakdown
                    {
                        CategoryName = group.First().category.Name,
                        TotalAmount = group.Sum(x => x.expense.Amount),
                        Percentage = totalExpense > 0
                            ? Math.Round(group.Sum(x => x.expense.Amount) / totalExpense * 100, 2)
                            : 0,
                        Color = group.First().category.Color
                    })
                        .ToList();

            List<CategoryBreakdown> incomeCategoryBreakdown = expensesWithCategory
                .Where(x => x.category.Type == CategoryType.Income)
                .GroupBy(x => x.category.Id)
                    .Select(group => new CategoryBreakdown
                    {
                        CategoryName = group.First().category.Name,
                        TotalAmount = group.Sum(x => x.expense.Amount),
                        Percentage = totalIncome > 0
                            ? Math.Round(group.Sum(x => x.expense.Amount) / totalIncome * 100, 2)
                            : 0,
                        Color = group.First().category.Color
                    })
                        .ToList();

            DateTimeOffset now = this.systemTypeBroker.GetCurrentDateTimeOffset();
            int daysToMonday = (int)now.DayOfWeek == 0 ? 6 : (int)now.DayOfWeek - 1;
            DateTimeOffset weekStart = new DateTimeOffset(now.Date.AddDays(-daysToMonday), now.Offset);

            decimal weeklyIncome = expensesWithCategory
                .Where(x => x.expense.CreatedDate >= weekStart && x.category.Type == CategoryType.Income)
                    .Sum(x => x.expense.Amount);

            decimal weeklyExpense = expensesWithCategory
                .Where(x => x.expense.CreatedDate >= weekStart && x.category.Type == CategoryType.Expense)
                    .Sum(x => x.expense.Amount);

            List<string> insights = GenerateInsights(totalIncome, totalExpense, expenseCategoryBreakdown);

            return new DashboardSummary
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                NetBalance = totalIncome - totalExpense,
                WeeklyIncome = weeklyIncome,
                WeeklyExpense = weeklyExpense,
                RecentExpenses = recentExpenses,
                ExpenseCategoryBreakdown = expenseCategoryBreakdown,
                IncomeCategoryBreakdown = incomeCategoryBreakdown,
                Insights = insights
            };
        });

    private static List<string> GenerateInsights(
        decimal totalIncome,
        decimal totalExpense,
        List<CategoryBreakdown> categoryBreakdown)
    {
        var insights = new List<string>();

        if (totalIncome == 0)
            insights.Add("No income recorded. Add an income entry to start tracking your balance.");

        if (totalExpense > totalIncome)
            insights.Add("Warning: Your expenses exceed your income this period.");

        if (totalIncome > 0 && totalExpense <= totalIncome)
        {
            decimal savingsRate = Math.Round((totalIncome - totalExpense) / totalIncome * 100, 1);

            if (savingsRate >= 20)
                insights.Add($"Great work! You are saving {savingsRate}% of your income.");
            else if (savingsRate > 0)
                insights.Add($"You are saving {savingsRate}% of your income. Aim for 20% or more.");
        }

        foreach (CategoryBreakdown breakdown in categoryBreakdown)
        {
            if (breakdown.Percentage > 40)
                insights.Add($"Warning: You are spending {breakdown.Percentage}% of your expenses on {breakdown.CategoryName}.");
        }

        return insights;
    }
}
