// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Brokers;
using ExpenseTracker.Core.Api.Brokers.Identities;
using ExpenseTracker.Core.Api.Brokers.Loggings;
using ExpenseTracker.Core.Api.Brokers.Storages;
using ExpenseTracker.Core.Api.Middleware;
using ExpenseTracker.Core.Api.Models;
using ExpenseTracker.Core.Api.Services;
using ExpenseTracker.Core.Api.Services.Foundations.Auths;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddOData(options =>
        options.Select().Filter().OrderBy().Count().SetMaxTop(100));

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
                .AllowAnyMethod()));

ConfigureIdentity(builder);

var app = builder.Build();

using (IServiceScope scope = app.Services.CreateScope())
{
    StorageBroker storageBroker =
        scope.ServiceProvider.GetRequiredService<StorageBroker>();

    await storageBroker.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Loyiha API Dokumentatsiyasi")
               .WithTheme(ScalarTheme.DeepSpace)

               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseMiddleware<GlobalErrorHandlingMiddleware>();
app.UseCors();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapIdentityApi<ApplicationUser>();
app.Run();

static void ConfigureIdentity(WebApplicationBuilder builder)
{
    builder.Services.AddDbContext<StorageBroker>(options =>
        options.UseNpgsql(
            builder.Configuration.GetConnectionString("DefaultConnection")));

    builder.Services.AddHttpContextAccessor();

    builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<StorageBroker>()
        .AddDefaultTokenProviders();

    builder.Services.AddScoped<IStorageBroker>(
        serviceProvider => serviceProvider.GetRequiredService<StorageBroker>());

    builder.Services.AddScoped<IIdentityBroker, IdentityBroker>();
    builder.Services.AddScoped<ILoggingBroker, LoggingBroker>();
    builder.Services.AddScoped<ISystemTypeBroker, SystemTypeBroker>();
    builder.Services.AddScoped<IExpenseService, ExpenseService>();
    builder.Services.AddScoped<ICategoryService, CategoryService>();
    builder.Services.AddScoped<IDashboardService, DashboardService>();
    builder.Services.AddScoped<IAuthService, AuthService>();
}
