using System.ComponentModel.DataAnnotations;

namespace CartinhaPapaiNoel.Application.DTOs;

public class CreateLetterDto
{
    [Required(ErrorMessage = "Child name is required")]
    [StringLength(255, MinimumLength = 3, ErrorMessage = "Child name must be between 3 and 255 characters")]
    public string ChildName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required")]
    public AddressDto Address { get; set; } = new();

    [Required(ErrorMessage = "Child age is required")]
    [Range(1, 14, ErrorMessage = "Child age must be between 1 and 14 years")]
    public int ChildAge { get; set; }

    [Required(ErrorMessage = "Letter text is required")]
    [StringLength(500, ErrorMessage = "Letter text must not exceed 500 characters")]
    public string LetterText { get; set; } = string.Empty;
}