using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Librium.API.DTOs.Request;
using Librium.API.DTOs.Response;
using Librium.Domain.Entities;
using Librium.Domain.Interfaces.Services;

namespace Librium.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;
    private readonly IMapper _mapper;

    public BookController(IBookService bookService, IMapper mapper)
    {
        _bookService = bookService;
        _mapper      = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookResponseDTO>>> GetAll()
    {
        var books = await _bookService.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<BookResponseDTO>>(books));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookResponseDTO>> GetById(int id)
    {
        var book = await _bookService.GetByIdAsync(id);
        if (book == null)
            return NotFound(new { message = $"Libro con ID {id} no encontrado." });
        return Ok(_mapper.Map<BookResponseDTO>(book));
    }

    [HttpGet("by-category/{categoryId}")]
    public async Task<ActionResult<IEnumerable<BookResponseDTO>>> GetByCategory(int categoryId)
    {
        var books = await _bookService.GetByCategoryAsync(categoryId);
        return Ok(_mapper.Map<IEnumerable<BookResponseDTO>>(books));
    }

    [HttpGet("by-author/{authorId}")]
    public async Task<ActionResult<IEnumerable<BookResponseDTO>>> GetByAuthor(int authorId)
    {
        var books = await _bookService.GetByAuthorAsync(authorId);
        return Ok(_mapper.Map<IEnumerable<BookResponseDTO>>(books));
    }

    [HttpPost]
    public async Task<ActionResult<BookResponseDTO>> Create(BookRequestDTO dto)
    {
        try
        {
            var book    = _mapper.Map<Book>(dto);
            var created = await _bookService.CreateAsync(book);
            var full    = await _bookService.GetByIdAsync(created.Id);
            var response = _mapper.Map<BookResponseDTO>(full);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (KeyNotFoundException ex)      { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, BookRequestDTO dto)
    {
        try
        {
            var book = _mapper.Map<Book>(dto);
            await _bookService.UpdateAsync(id, book);
            return NoContent();
        }
        catch (KeyNotFoundException ex)      { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _bookService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
