namespace CartinhaPapaiNoel.Application.DTOs;

public class LetterResponseDto
{
    public int Id { get; set; }
    public string ChildName { get; set; } = string.Empty;
    public AddressDto Address { get; set; } = new();
    public int ChildAge { get; set; }
    public string LetterText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}