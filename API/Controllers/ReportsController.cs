using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IBorrowService _borrowService;

    public ReportsController(IBorrowService borrowService)
    {
        _borrowService = borrowService;
    }

    [HttpGet("monthly-borrows")]
    public async Task<IActionResult> GetMonthlyBorrows()
    {
        var result = await _borrowService.GetMonthlyBorrowsAsync();
        return Ok(result.Data);
    }
}
