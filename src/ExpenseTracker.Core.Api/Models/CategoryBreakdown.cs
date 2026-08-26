// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

namespace ExpenseTracker.Core.Api.Models;

public class CategoryBreakdown
{
    public string CategoryName { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal Percentage { get; set; }
    public string Color { get; set; }
}
