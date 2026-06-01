using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Librium.Domain.Entities;
using Librium.Domain.Interfaces.Repositories;
using Librium.Domain.Interfaces.Services;

namespace Librium.Domain.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly ILogger<MemberService> _logger;

    public MemberService(IMemberRepository memberRepository, ILogger<MemberService> logger)
    {
        _memberRepository = memberRepository;
        _logger           = logger;
    }

    public async Task<IEnumerable<Member>> GetAllAsync()
        => await _memberRepository.GetAllAsync();

    public async Task<Member?> GetByIdAsync(int id)
        => await _memberRepository.GetByIdAsync(id);

    public async Task<Member?> GetByCodeAsync(string memberCode)
        => await _memberRepository.GetByCodeAsync(memberCode);

    public async Task<Member> CreateAsync(Member member)
    {
        if (string.IsNullOrWhiteSpace(member.Email))
            throw new InvalidOperationException("El email es requerido.");

        var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        if (!regex.IsMatch(member.Email))
            throw new InvalidOperationException($"El email '{member.Email}' no tiene un formato válido.");

        if (await _memberRepository.ExistsByEmailAsync(member.Email))
            throw new InvalidOperationException($"Ya existe un miembro con el email '{member.Email}'.");

        if (string.IsNullOrWhiteSpace(member.MemberCode))
            member.MemberCode = $"MBR-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";

        if (await _memberRepository.ExistsByCodeAsync(member.MemberCode))
            throw new InvalidOperationException($"Ya existe un miembro con el código '{member.MemberCode}'.");

        _logger.LogInformation("Creando miembro: {Email}", member.Email);
        return await _memberRepository.CreateAsync(member);
    }

    public async Task UpdateAsync(int id, Member member)
    {
        if (!await _memberRepository.ExistsAsync(id))
            throw new KeyNotFoundException($"No se encontró el miembro con ID {id}.");

        if (string.IsNullOrWhiteSpace(member.Email))
            throw new InvalidOperationException("El email es requerido.");

        if (await _memberRepository.ExistsByEmailExcludingIdAsync(member.Email, id))
            throw new InvalidOperationException($"Ya existe otro miembro con el email '{member.Email}'.");

        await _memberRepository.UpdateAsync(id, member);
    }

    public async Task DeleteAsync(int id)
    {
        if (!await _memberRepository.ExistsAsync(id))
            throw new KeyNotFoundException($"No se encontró el miembro con ID {id}.");

        await _memberRepository.DeleteAsync(id);
    }
}
