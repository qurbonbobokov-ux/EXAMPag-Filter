namespace Application.DTOs;

public class TopBorrowedBookDto
{
    public string BookTitle { get; set; } = string.Empty;
    public int TotalBorrows { get; set; }
}
