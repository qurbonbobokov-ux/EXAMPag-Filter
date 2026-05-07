using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IBorrowService _borrowService;

    public DashboardController(IBorrowService borrowService)
    {
        _borrowService = borrowService;
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        var result = await _borrowService.GetDashboardStatisticsAsync();
        return Ok(result.Data);
    }
}
