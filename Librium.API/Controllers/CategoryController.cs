using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Librium.API.DTOs.Request;
using Librium.API.DTOs.Response;
using Librium.Domain.Entities;
using Librium.Domain.Interfaces.Services;

namespace Librium.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly IMapper _mapper;

    public CategoryController(ICategoryService categoryService, IMapper mapper)
    {
        _categoryService = categoryService;
        _mapper          = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryResponseDTO>>> GetAll()
    {
        var categories = await _categoryService.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<CategoryResponseDTO>>(categories));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryResponseDTO>> GetById(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category == null)
            return NotFound(new { message = $"Categoría con ID {id} no encontrada." });
        return Ok(_mapper.Map<CategoryResponseDTO>(category));
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponseDTO>> Create(CategoryRequestDTO dto)
    {
        try
        {
            var category = _mapper.Map<Category>(dto);
            var created  = await _categoryService.CreateAsync(category);
            var response = _mapper.Map<CategoryResponseDTO>(created);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, CategoryRequestDTO dto)
    {
        try
        {
            var category = _mapper.Map<Category>(dto);
            await _categoryService.UpdateAsync(id, category);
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
            await _categoryService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
