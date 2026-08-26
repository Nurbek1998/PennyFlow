// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Core.Api.Brokers.Storages;

public partial class StorageBroker : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IStorageBroker
{
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<Category> Categories { get; set; }

    public StorageBroker(DbContextOptions<StorageBroker> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        SeedCategories(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }

    private static void SeedCategories(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category
            {
                Id = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890"),
                Name = "Salary",
                Type = CategoryType.Income,
                Color = "#4CAF50"
            },
            new Category
            {
                Id = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901"),
                Name = "Food",
                Type = CategoryType.Expense,
                Color = "#FF5722"
            },
            new Category
            {
                Id = Guid.Parse("c3d4e5f6-a7b8-9012-cdef-123456789012"),
                Name = "Transport",
                Type = CategoryType.Expense,
                Color = "#2196F3"
            },
            new Category
            {
                Id = Guid.Parse("d4e5f6a7-b8c9-0123-def0-234567890123"),
                Name = "Utilities",
                Type = CategoryType.Expense,
                Color = "#FF9800"
            },
            new Category
            {
                Id = Guid.Parse("e5f6a7b8-c9d0-1234-ef01-345678901234"),
                Name = "Entertainment",
                Type = CategoryType.Expense,
                Color = "#9C27B0"
            });
    }

    public async ValueTask<T> InsertAsync<T>(T entity) where T : class
    {
        await Set<T>().AddAsync(entity);
        await SaveChangesAsync();

        return entity;
    }

    public async ValueTask<T?> SelectByIdAsync<T>(Guid id) where T : class =>
        await Set<T>().FindAsync(id);

    public async ValueTask<T> UpdateAsync<T>(T entity) where T : class
    {
        Set<T>().Update(entity);
        await SaveChangesAsync();

        return entity;
    }

    public async ValueTask<T> DeleteAsync<T>(T entity) where T : class
    {
        Set<T>().Remove(entity);
        await SaveChangesAsync();

        return entity;
    }

    public ValueTask<IQueryable<T>> SelectAllAsync<T>() where T : class =>
        ValueTask.FromResult(Set<T>().AsQueryable());
}
