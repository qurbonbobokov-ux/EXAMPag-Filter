namespace Application.DTOs;

public class BookStatisticsDto
{
    public int TotalBooks { get; set; }
    public decimal AveragePrice { get; set; }
    public int TotalBorrows { get; set; }
}
