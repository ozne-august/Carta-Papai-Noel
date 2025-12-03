using CartinhaPapaiNoel.Application.DTOs;
using CartinhaPapaiNoel.Application.Interfaces;
using CartinhaPapaiNoel.Data.Repositories;
using CartinhaPapaiNoel.Domain.Entities;

namespace CartinhaPapaiNoel.Application.Services;

public class LetterService : ILetterService
{
    private readonly ILetterRepository _letterRepository;

    public LetterService(ILetterRepository letterRepository)
    {
        _letterRepository = letterRepository;
    }

    public async Task<LetterResponseDto> CreateLetterAsync(CreateLetterDto createLetterDto)
    {
        try
        {
            var address = new Address(
                createLetterDto.Address.Street,
                createLetterDto.Address.Number,
                createLetterDto.Address.Neighborhood,
                createLetterDto.Address.City,
                createLetterDto.Address.State,
                createLetterDto.Address.ZipCode
            );

            var letter = new Letter(
                createLetterDto.ChildName,
                address,
                createLetterDto.ChildAge,
                createLetterDto.LetterText
            );

            var createdLetter = await _letterRepository.CreateAsync(letter);

            return MapToResponseDto(createdLetter);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidOperationException($"Validation error: {ex.Message}", ex);
        }
    }

    public async Task<IEnumerable<LetterResponseDto>> GetAllLettersAsync()
    {
        var letters = await _letterRepository.GetAllAsync();
        return letters.Select(MapToResponseDto);
    }

    public async Task<LetterResponseDto?> GetLetterByIdAsync(int id)
    {
        var letter = await _letterRepository.GetByIdAsync(id);
        return letter == null ? null : MapToResponseDto(letter);
    }

    private static LetterResponseDto MapToResponseDto(Letter letter)
    {
        return new LetterResponseDto
        {
            Id = letter.Id,
            ChildName = letter.ChildName,
            Address = new AddressDto
            {
                Street = letter.Address.Street,
                Number = letter.Address.Number,
                Neighborhood = letter.Address.Neighborhood,
                City = letter.Address.City,
                State = letter.Address.State,
                ZipCode = letter.Address.ZipCode
            },
            ChildAge = letter.ChildAge,
            LetterText = letter.LetterText,
            CreatedAt = letter.CreatedAt
        };
    }
}