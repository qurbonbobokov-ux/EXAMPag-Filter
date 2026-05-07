using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateUpdateBookRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Author { get; set; } = string.Empty;

    [Range(0.01, 1000)]
    public decimal Price { get; set; }

    [Range(1450, 2100)]
    public int PublishedYear { get; set; }

    [Required]
    public int CategoryId { get; set; }
}
