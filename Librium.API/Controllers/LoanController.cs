using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Librium.API.DTOs.Request;
using Librium.API.DTOs.Response;
using Librium.Domain.Entities;
using Librium.Domain.Interfaces.Services;

namespace Librium.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoanController : ControllerBase
{
    private readonly ILoanService _loanService;
    private readonly IMapper _mapper;

    public LoanController(ILoanService loanService, IMapper mapper)
    {
        _loanService = loanService;
        _mapper      = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LoanResponseDTO>>> GetAll()
    {
        var loans = await _loanService.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<LoanResponseDTO>>(loans));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LoanResponseDTO>> GetById(int id)
    {
        var loan = await _loanService.GetByIdAsync(id);
        if (loan == null)
            return NotFound(new { message = $"Préstamo con ID {id} no encontrado." });
        return Ok(_mapper.Map<LoanResponseDTO>(loan));
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<LoanResponseDTO>>> GetActive()
    {
        var loans = await _loanService.GetActiveLoansAsync();
        return Ok(_mapper.Map<IEnumerable<LoanResponseDTO>>(loans));
    }

    [HttpGet("overdue")]
    public async Task<ActionResult<IEnumerable<LoanResponseDTO>>> GetOverdue()
    {
        var loans = await _loanService.GetOverdueLoansAsync();
        return Ok(_mapper.Map<IEnumerable<LoanResponseDTO>>(loans));
    }

    [HttpGet("by-member/{memberId}")]
    public async Task<ActionResult<IEnumerable<LoanResponseDTO>>> GetByMember(int memberId)
    {
        var loans = await _loanService.GetByMemberAsync(memberId);
        return Ok(_mapper.Map<IEnumerable<LoanResponseDTO>>(loans));
    }

    [HttpPost]
    public async Task<ActionResult<LoanResponseDTO>> Create(LoanRequestDTO dto)
    {
        try
        {
            var loan    = _mapper.Map<Loan>(dto);
            var created = await _loanService.CreateAsync(loan);
            var full    = await _loanService.GetByIdAsync(created.Id);
            var response = _mapper.Map<LoanResponseDTO>(full);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (KeyNotFoundException ex)      { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPatch("{id}/return")]
    public async Task<ActionResult<LoanResponseDTO>> ReturnBook(int id)
    {
        try
        {
            await _loanService.ReturnBookAsync(id);
            var full     = await _loanService.GetByIdAsync(id);
            var response = _mapper.Map<LoanResponseDTO>(full);
            return Ok(response);
        }
        catch (KeyNotFoundException ex)      { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _loanService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
