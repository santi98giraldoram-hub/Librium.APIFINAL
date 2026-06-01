using Microsoft.Extensions.Logging;
using Librium.Domain.Entities;
using Librium.Domain.Enums;
using Librium.Domain.Interfaces.Repositories;
using Librium.Domain.Interfaces.Services;

namespace Librium.Domain.Services;

public class BookService : IBookService
{
    private readonly IBookRepository     _bookRepository;
    private readonly IAuthorRepository   _authorRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<BookService> _logger;

    public BookService(
        IBookRepository bookRepository,
        IAuthorRepository authorRepository,
        ICategoryRepository categoryRepository,
        ILogger<BookService> logger)
    {
        _bookRepository     = bookRepository;
        _authorRepository   = authorRepository;
        _categoryRepository = categoryRepository;
        _logger             = logger;
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
        => await _bookRepository.GetAllAsync();

    public async Task<Book?> GetByIdAsync(int id)
        => await _bookRepository.GetWithDetailsAsync(id);

    public async Task<IEnumerable<Book>> GetByCategoryAsync(int categoryId)
        => await _bookRepository.GetByCategoryAsync(categoryId);

    public async Task<IEnumerable<Book>> GetByAuthorAsync(int authorId)
        => await _bookRepository.GetByAuthorAsync(authorId);

    public async Task<Book> CreateAsync(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
            throw new InvalidOperationException("El título del libro es requerido.");
        if (string.IsNullOrWhiteSpace(book.ISBN))
            throw new InvalidOperationException("El ISBN del libro es requerido.");
        if (book.TotalCopies < 0)
            throw new InvalidOperationException("El número de copias no puede ser negativo.");

        if (await _bookRepository.ExistsByISBNAsync(book.ISBN))
            throw new InvalidOperationException($"Ya existe un libro con el ISBN '{book.ISBN}'.");

        if (!await _authorRepository.ExistsAsync(book.AuthorId))
            throw new KeyNotFoundException($"No se encontró el autor con ID {book.AuthorId}.");

        if (!await _categoryRepository.ExistsAsync(book.CategoryId))
            throw new KeyNotFoundException($"No se encontró la categoría con ID {book.CategoryId}.");

        book.AvailableCopies = book.TotalCopies;
        book.Status          = book.TotalCopies > 0 ? BookStatus.Available : BookStatus.Maintenance;

        _logger.LogInformation("Creando libro: {Title}", book.Title);
        return await _bookRepository.CreateAsync(book);
    }

    public async Task UpdateAsync(int id, Book book)
    {
        if (!await _bookRepository.ExistsAsync(id))
            throw new KeyNotFoundException($"No se encontró el libro con ID {id}.");

        if (string.IsNullOrWhiteSpace(book.Title))
            throw new InvalidOperationException("El título del libro es requerido.");

        if (await _bookRepository.ExistsByISBNExcludingIdAsync(book.ISBN, id))
            throw new InvalidOperationException($"Ya existe otro libro con el ISBN '{book.ISBN}'.");

        if (!await _authorRepository.ExistsAsync(book.AuthorId))
            throw new KeyNotFoundException($"No se encontró el autor con ID {book.AuthorId}.");

        if (!await _categoryRepository.ExistsAsync(book.CategoryId))
            throw new KeyNotFoundException($"No se encontró la categoría con ID {book.CategoryId}.");

        await _bookRepository.UpdateAsync(id, book);
    }

    public async Task DeleteAsync(int id)
    {
        if (!await _bookRepository.ExistsAsync(id))
            throw new KeyNotFoundException($"No se encontró el libro con ID {id}.");

        await _bookRepository.DeleteAsync(id);
    }
}
