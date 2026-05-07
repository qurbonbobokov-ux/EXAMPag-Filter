using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowsController : ControllerBase
{
    private readonly IBorrowService _borrowService;

    public BorrowsController(IBorrowService borrowService)
    {
        _borrowService = borrowService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUpdateBorrowRequest request)
    {
        var result = await _borrowService.CreateAsync(request);
        return result.IsSuccess ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data) : BadRequest(result.Error);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _borrowService.GetAllAsync();
        return Ok(result.Data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _borrowService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.Error);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CreateUpdateBorrowRequest request)
    {
        var result = await _borrowService.UpdateAsync(id, request);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _borrowService.DeleteAsync(id);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var result = await _borrowService.GetActiveBorrowsAsync();
        return Ok(result.Data);
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] int memberId)
    {
        var result = await _borrowService.GetHistoryByMemberAsync(memberId);
        return Ok(result.Data);
    }
}
