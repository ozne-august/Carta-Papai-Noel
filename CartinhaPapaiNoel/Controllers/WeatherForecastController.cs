using CartinhaPapaiNoel.Application.DTOs;
using CartinhaPapaiNoel.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CartinhaPapaiNoel.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LettersController : ControllerBase
{
    private readonly ILetterService _letterService;
    private readonly ILogger<LettersController> _logger;

    public LettersController(ILetterService letterService, ILogger<LettersController> logger)
    {
        _letterService = letterService;
        _logger = logger;
    }

    /// <summary>
    /// Cria uma nova cartinha para o Papai Noel
    /// </summary>
    /// <param name="createLetterDto">Dados da cartinha</param>
    /// <returns>Cartinha criada</returns>
    [HttpPost]
    public async Task<ActionResult<LetterResponseDto>> CreateLetter([FromBody] CreateLetterDto createLetterDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _letterService.CreateLetterAsync(createLetterDto);
            
            _logger.LogInformation("Letter created successfully for child: {ChildName}", createLetterDto.ChildName);
            
            return CreatedAtAction(nameof(GetLetterById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Validation error while creating letter for child: {ChildName}", createLetterDto.ChildName);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while creating letter for child: {ChildName}", createLetterDto.ChildName);
            return StatusCode(500, new { error = "Internal server error occurred while processing your request." });
        }
    }

    /// <summary>
    /// Lista todas as cartinhas para o Papai Noel
    /// </summary>
    /// <returns>Lista de cartinhas</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LetterResponseDto>>> GetAllLetters()
    {
        try
        {
            var letters = await _letterService.GetAllLettersAsync();
            
            _logger.LogInformation("Retrieved {Count} letters", letters.Count());
            
            return Ok(letters);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while retrieving all letters");
            return StatusCode(500, new { error = "Internal server error occurred while retrieving letters." });
        }
    }

    /// <summary>
    /// Obtém uma cartinha específica pelo ID
    /// </summary>
    /// <param name="id">ID da cartinha</param>
    /// <returns>Cartinha encontrada</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<LetterResponseDto>> GetLetterById(int id)
    {
        try
        {
            var letter = await _letterService.GetLetterByIdAsync(id);
            
            if (letter == null)
            {
                _logger.LogWarning("Letter with ID {Id} not found", id);
                return NotFound(new { error = $"Letter with ID {id} not found." });
            }

            _logger.LogInformation("Retrieved letter with ID: {Id}", id);
            
            return Ok(letter);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while retrieving letter with ID: {Id}", id);
            return StatusCode(500, new { error = "Internal server error occurred while retrieving the letter." });
        }
    }
}
