using CartinhaPapaiNoel.Application.DTOs;

namespace CartinhaPapaiNoel.Application.Interfaces;

public interface ILetterService
{
    Task<LetterResponseDto> CreateLetterAsync(CreateLetterDto createLetterDto);
    Task<IEnumerable<LetterResponseDto>> GetAllLettersAsync();
    Task<LetterResponseDto?> GetLetterByIdAsync(int id);
}