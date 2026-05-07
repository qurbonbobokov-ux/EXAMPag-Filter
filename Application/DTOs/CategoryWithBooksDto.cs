namespace Application.DTOs;

public class CategoryWithBooksDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public IEnumerable<BookDto> Books { get; set; } = Array.Empty<BookDto>();
}
