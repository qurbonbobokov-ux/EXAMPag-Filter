using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateUpdateMemberRequest
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
