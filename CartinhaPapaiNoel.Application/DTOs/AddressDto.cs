using System.ComponentModel.DataAnnotations;

namespace CartinhaPapaiNoel.Application.DTOs;

public class AddressDto
{
    [Required(ErrorMessage = "Street is required")]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "Number is required")]
    public string Number { get; set; } = string.Empty;

    [Required(ErrorMessage = "Neighborhood is required")]
    public string Neighborhood { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "State is required")]
    public string State { get; set; } = string.Empty;

    [Required(ErrorMessage = "ZipCode is required")]
    public string ZipCode { get; set; } = string.Empty;
}