using CartinhaPapaiNoel.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CartinhaPapaiNoel.Data.Repositories;

public class LetterRepository : ILetterRepository
{
    private readonly CartinhaPapaiNoelContext _context;

    public LetterRepository(CartinhaPapaiNoelContext context)
    {
        _context = context;
    }

    public async Task<Letter> CreateAsync(Letter letter)
    {
        _context.Letters.Add(letter);
        await _context.SaveChangesAsync();
        return letter;
    }

    public async Task<IEnumerable<Letter>> GetAllAsync()
    {
        return await _context.Letters
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<Letter?> GetByIdAsync(int id)
    {
        return await _context.Letters.FirstOrDefaultAsync(x => x.Id == id);
    }
}