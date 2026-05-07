namespace Application.DTOs;

public class BookDetailsDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int PublishedYear { get; set; }
    public string Category { get; set; } = string.Empty;
    public IEnumerable<BorrowDto> Borrows { get; set; } = Array.Empty<BorrowDto>();
}
