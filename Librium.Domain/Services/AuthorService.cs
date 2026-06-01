using Microsoft.Extensions.Logging;
using Librium.Domain.Entities;
using Librium.Domain.Interfaces.Repositories;
using Librium.Domain.Interfaces.Services;

namespace Librium.Domain.Services;

public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _authorRepository;
    private readonly ILogger<AuthorService> _logger;

    public AuthorService(IAuthorRepository authorRepository, ILogger<AuthorService> logger)
    {
        _authorRepository = authorRepository;
        _logger           = logger;
    }

    public async Task<IEnumerable<Author>> GetAllAsync()
        => await _authorRepository.GetAllAsync();

    public async Task<Author?> GetByIdAsync(int id)
        => await _authorRepository.GetByIdAsync(id);

    public async Task<IEnumerable<Author>> GetWithBooksAsync()
        => await _authorRepository.GetWithBooksAsync();

    public async Task<Author> CreateAsync(Author author)
    {
        if (string.IsNullOrWhiteSpace(author.FirstName))
            throw new InvalidOperationException("El nombre del autor es requerido.");
        if (string.IsNullOrWhiteSpace(author.LastName))
            throw new InvalidOperationException("El apellido del autor es requerido.");

        if (await _authorRepository.ExistsByNameAsync(author.FirstName, author.LastName))
            throw new InvalidOperationException(
                $"Ya existe un autor con el nombre '{author.FirstName} {author.LastName}'.");

        _logger.LogInformation("Creando autor: {First} {Last}", author.FirstName, author.LastName);
        return await _authorRepository.CreateAsync(author);
    }

    public async Task UpdateAsync(int id, Author author)
    {
        if (!await _authorRepository.ExistsAsync(id))
            throw new KeyNotFoundException($"No se encontró el autor con ID {id}.");

        if (string.IsNullOrWhiteSpace(author.FirstName) || string.IsNullOrWhiteSpace(author.LastName))
            throw new InvalidOperationException("Nombre y apellido son requeridos.");

        if (await _authorRepository.ExistsByNameExcludingIdAsync(author.FirstName, author.LastName, id))
            throw new InvalidOperationException(
                $"Ya existe otro autor con el nombre '{author.FirstName} {author.LastName}'.");

        await _authorRepository.UpdateAsync(id, author);
    }

    public async Task DeleteAsync(int id)
    {
        if (!await _authorRepository.ExistsAsync(id))
            throw new KeyNotFoundException($"No se encontró el autor con ID {id}.");

        await _authorRepository.DeleteAsync(id);
    }
}
