// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Models;
using ExpenseTracker.Core.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Core.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService dashboardService;

    public DashboardController(IDashboardService dashboardService) =>
        this.dashboardService = dashboardService;

    [HttpGet("summary")]
    public async ValueTask<ActionResult<DashboardSummary>> GetDashboardSummaryAsync()
    {
        DashboardSummary summary =
            await this.dashboardService.RetrieveDashboardSummaryAsync();

        return Ok(summary);
    }
}
