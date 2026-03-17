using Domain.Codes;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class CodeRepository : ICodeRepository
{
    private readonly ApplicationDbContext _context;

    public CodeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Add(Code code) => _context.Codes.Add(code);

    public void Update(Code code) => _context.Codes.Update(code);

    public async Task<List<Code>> GetAll() => await _context.Codes.ToListAsync();

    public async Task<Code?> GetByIdAsync(int id) => await _context.Codes.Include(c => c.Enterprise).SingleOrDefaultAsync(c => c.Id == id);

    public async Task<List<Code>> GetAllByOwnerId(int ownerId) => await _context.Codes.Where(c => c.OwnerId == ownerId).ToListAsync();
}