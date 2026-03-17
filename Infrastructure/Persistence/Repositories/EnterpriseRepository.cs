using Domain.Enterprises;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class EnterpriseRepository : IEnterpriseRepository
{
    private readonly ApplicationDbContext _context;

    public EnterpriseRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Add(Enterprise enterprise) => _context.Enterprises.Add(enterprise);

    public async Task<List<Enterprise>> GetAll() => await _context.Enterprises.ToListAsync();

    public async Task<Enterprise?> GetByIdAsync(int id) => await _context.Enterprises.SingleOrDefaultAsync(e => e.Id == id);

    public void Update(Enterprise enterprise) => _context.Enterprises.Update(enterprise);
}