using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateUpdateBorrowRequest
{
    [Required]
    public int BookId { get; set; }

    [Required]
    public int MemberId { get; set; }

    public DateTime BorrowDate { get; set; } = DateTime.UtcNow;
    public DateTime? ReturnDate { get; set; }
}
