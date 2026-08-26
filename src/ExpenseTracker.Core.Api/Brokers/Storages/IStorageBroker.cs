// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

namespace ExpenseTracker.Core.Api.Brokers.Storages;

public interface IStorageBroker
{
    ValueTask<T> InsertAsync<T>(T entity) where T : class;
    ValueTask<T?> SelectByIdAsync<T>(Guid id) where T : class;
    ValueTask<T> UpdateAsync<T>(T entity) where T : class;
    ValueTask<T> DeleteAsync<T>(T entity) where T : class;
    ValueTask<IQueryable<T>> SelectAllAsync<T>() where T : class;
}
