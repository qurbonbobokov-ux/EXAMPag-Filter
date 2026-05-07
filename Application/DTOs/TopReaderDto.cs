namespace Application.DTOs;

public class TopReaderDto
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public int TotalBorrows { get; set; }
}
