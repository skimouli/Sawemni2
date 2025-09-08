using Sawemni.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Sawemni.Application.Abstractions.Data;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    //DbSet<TodoItem> TodoItems { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
