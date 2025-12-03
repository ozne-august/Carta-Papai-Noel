using CartinhaPapaiNoel.Domain.Entities;

namespace CartinhaPapaiNoel.Data.Repositories;

public interface ILetterRepository
{
    Task<Letter> CreateAsync(Letter letter);
    Task<IEnumerable<Letter>> GetAllAsync();
    Task<Letter?> GetByIdAsync(int id);
}