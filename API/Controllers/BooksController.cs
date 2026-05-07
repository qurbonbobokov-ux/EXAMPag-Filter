using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUpdateBookRequest request)
    {
        var result = await _bookService.CreateAsync(request);
        return result.IsSuccess ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data) : BadRequest(result.Error);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _bookService.GetAllAsync(page, pageSize);
        return Ok(result.Data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _bookService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.Error);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CreateUpdateBookRequest request)
    {
        var result = await _bookService.UpdateAsync(id, request);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _bookService.DeleteAsync(id);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    [HttpGet("filter")]
    public async Task<IActionResult> Filter([FromQuery] BookFilterRequest request)
    {
        var result = await _bookService.FilterAsync(request);
        return Ok(result.Data);
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        var result = await _bookService.GetStatisticsAsync();
        return Ok(result.Data);
    }

    [HttpGet("top-borrowed")]
    public async Task<IActionResult> GetTopBorrowed()
    {
        var result = await _bookService.GetTopBorrowedAsync();
        return Ok(result.Data);
    }

    [HttpGet("details/{id:int}")]
    public async Task<IActionResult> GetDetails(int id)
    {
        var result = await _bookService.GetDetailsAsync(id);
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.Error);
    }
}
