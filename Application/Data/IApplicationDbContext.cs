using Domain.Codes;
using Domain.Enterprises;
using Microsoft.EntityFrameworkCore;

namespace Application.Data;

public interface IApplicationDbContext
{
    DbSet<Enterprise> Enterprises { get; set; }

    DbSet<Code> Codes { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
} 