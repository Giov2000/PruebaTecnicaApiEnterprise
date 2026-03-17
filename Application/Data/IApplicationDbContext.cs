using Domain.Enterprises;
using Microsoft.EntityFrameworkCore;

namespace Application.Data;

public interface IApplicationDbContext
{
    DbSet<Enterprise> Enterprises { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
} 