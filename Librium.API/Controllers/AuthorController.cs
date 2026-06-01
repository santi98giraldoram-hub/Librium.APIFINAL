using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Librium.API.DTOs.Request;
using Librium.API.DTOs.Response;
using Librium.Domain.Entities;
using Librium.Domain.Interfaces.Services;

namespace Librium.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorController : ControllerBase
{
    private readonly IAuthorService _authorService;
    private readonly IMapper _mapper;

    public AuthorController(IAuthorService authorService, IMapper mapper)
    {
        _authorService = authorService;
        _mapper        = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorResponseDTO>>> GetAll()
    {
        var authors = await _authorService.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<AuthorResponseDTO>>(authors));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AuthorResponseDTO>> GetById(int id)
    {
        var author = await _authorService.GetByIdAsync(id);
        if (author == null)
            return NotFound(new { message = $"Autor con ID {id} no encontrado." });
        return Ok(_mapper.Map<AuthorResponseDTO>(author));
    }

    [HttpGet("with-books")]
    public async Task<ActionResult<IEnumerable<AuthorResponseDTO>>> GetWithBooks()
    {
        var authors = await _authorService.GetWithBooksAsync();
        return Ok(_mapper.Map<IEnumerable<AuthorResponseDTO>>(authors));
    }

    [HttpPost]
    public async Task<ActionResult<AuthorResponseDTO>> Create(AuthorRequestDTO dto)
    {
        try
        {
            var author   = _mapper.Map<Author>(dto);
            var created  = await _authorService.CreateAsync(author);
            var response = _mapper.Map<AuthorResponseDTO>(created);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, AuthorRequestDTO dto)
    {
        try
        {
            var author = _mapper.Map<Author>(dto);
            await _authorService.UpdateAsync(id, author);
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
            await _authorService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
