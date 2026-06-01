using Librium.DataAcces.Context;
using Librium.Domain.Entities;
using Librium.Domain.Enums;

namespace Librium.DataAcces.Seeders;

public static class DataSeeder
{
    public static async Task SeedAsync(LibriumDbContext context)
    {
        if (!context.Categories.Any())
        {
            context.Categories.AddRange(
                new Category { Name = "Novela",     Description = "Ficción literaria de larga extensión",      CreatedAt = DateTime.UtcNow },
                new Category { Name = "Ciencia",    Description = "Libros de ciencias naturales y exactas",    CreatedAt = DateTime.UtcNow },
                new Category { Name = "Historia",   Description = "Historia universal y regional",             CreatedAt = DateTime.UtcNow },
                new Category { Name = "Tecnología", Description = "Informática y desarrollo de software",      CreatedAt = DateTime.UtcNow },
                new Category { Name = "Filosofía",  Description = "Obras filosóficas y de pensamiento",        CreatedAt = DateTime.UtcNow }
            );
            await context.SaveChangesAsync();
        }

        if (!context.Authors.Any())
        {
            context.Authors.AddRange(
                new Author { FirstName = "Gabriel",   LastName = "García Márquez", Nationality = "Colombiano",     Biography = "Premio Nobel de Literatura 1982.", CreatedAt = DateTime.UtcNow },
                new Author { FirstName = "Isaac",     LastName = "Asimov",         Nationality = "Estadounidense", Biography = "Maestro de la ciencia ficción.",   CreatedAt = DateTime.UtcNow },
                new Author { FirstName = "Yuval",     LastName = "Harari",         Nationality = "Israelí",        Biography = "Autor de Sapiens.",                CreatedAt = DateTime.UtcNow },
                new Author { FirstName = "Robert",    LastName = "Martin",         Nationality = "Estadounidense", Biography = "Autor de Clean Code.",             CreatedAt = DateTime.UtcNow },
                new Author { FirstName = "Friedrich", LastName = "Nietzsche",      Nationality = "Alemán",         Biography = "Filósofo del siglo XIX.",          CreatedAt = DateTime.UtcNow }
            );
            await context.SaveChangesAsync();
        }

        if (!context.Books.Any())
        {
            var novel      = context.Categories.First(c => c.Name == "Novela");
            var science    = context.Categories.First(c => c.Name == "Ciencia");
            var history    = context.Categories.First(c => c.Name == "Historia");
            var tech       = context.Categories.First(c => c.Name == "Tecnología");
            var philosophy = context.Categories.First(c => c.Name == "Filosofía");

            var gabo      = context.Authors.First(a => a.LastName == "García Márquez");
            var asimov    = context.Authors.First(a => a.LastName == "Asimov");
            var harari    = context.Authors.First(a => a.LastName == "Harari");
            var martin    = context.Authors.First(a => a.LastName == "Martin");
            var nietzsche = context.Authors.First(a => a.LastName == "Nietzsche");

            context.Books.AddRange(
                new Book { Title = "Cien Años de Soledad",            ISBN = "978-0-06-088328-7", PublishedYear = 1967, TotalCopies = 5, AvailableCopies = 5, Status = BookStatus.Available, AuthorId = gabo.Id,      CategoryId = novel.Id,      CreatedAt = DateTime.UtcNow },
                new Book { Title = "El amor en los tiempos del cólera", ISBN = "978-0-307-38979-2", PublishedYear = 1985, TotalCopies = 3, AvailableCopies = 3, Status = BookStatus.Available, AuthorId = gabo.Id,    CategoryId = novel.Id,      CreatedAt = DateTime.UtcNow },
                new Book { Title = "Fundación",                        ISBN = "978-0-553-29335-7", PublishedYear = 1951, TotalCopies = 4, AvailableCopies = 3, Status = BookStatus.Available, AuthorId = asimov.Id,    CategoryId = science.Id,    CreatedAt = DateTime.UtcNow },
                new Book { Title = "Yo, Robot",                        ISBN = "978-0-553-29438-5", PublishedYear = 1950, TotalCopies = 3, AvailableCopies = 3, Status = BookStatus.Available, AuthorId = asimov.Id,    CategoryId = science.Id,    CreatedAt = DateTime.UtcNow },
                new Book { Title = "Sapiens",                          ISBN = "978-0-06-231609-7", PublishedYear = 2011, TotalCopies = 6, AvailableCopies = 5, Status = BookStatus.Available, AuthorId = harari.Id,    CategoryId = history.Id,    CreatedAt = DateTime.UtcNow },
                new Book { Title = "Homo Deus",                        ISBN = "978-0-06-246431-6", PublishedYear = 2015, TotalCopies = 4, AvailableCopies = 4, Status = BookStatus.Available, AuthorId = harari.Id,    CategoryId = history.Id,    CreatedAt = DateTime.UtcNow },
                new Book { Title = "Clean Code",                       ISBN = "978-0-13-235088-4", PublishedYear = 2008, TotalCopies = 5, AvailableCopies = 5, Status = BookStatus.Available, AuthorId = martin.Id,    CategoryId = tech.Id,       CreatedAt = DateTime.UtcNow },
                new Book { Title = "Así habló Zaratustra",             ISBN = "978-0-14-044118-5", PublishedYear = 1883, TotalCopies = 2, AvailableCopies = 2, Status = BookStatus.Available, AuthorId = nietzsche.Id, CategoryId = philosophy.Id, CreatedAt = DateTime.UtcNow }
            );
            await context.SaveChangesAsync();
        }

        if (!context.Members.Any())
        {
            context.Members.AddRange(
                new Member { FirstName = "Carlos",    LastName = "Pérez",    Email = "carlos.perez@correo.com",    Phone = "3001234567", MemberCode = "MBR-20240101-1001", IsActive = true,  CreatedAt = DateTime.UtcNow },
                new Member { FirstName = "Ana",       LastName = "González", Email = "ana.gonzalez@correo.com",    Phone = "3019876543", MemberCode = "MBR-20240101-1002", IsActive = true,  CreatedAt = DateTime.UtcNow },
                new Member { FirstName = "Luis",      LastName = "Martínez", Email = "luis.martinez@correo.com",   Phone = "3104567890", MemberCode = "MBR-20240101-1003", IsActive = true,  CreatedAt = DateTime.UtcNow },
                new Member { FirstName = "Valentina", LastName = "Ríos",     Email = "valentina.rios@correo.com",  Phone = "3155678901", MemberCode = "MBR-20240101-1004", IsActive = true,  CreatedAt = DateTime.UtcNow },
                new Member { FirstName = "Jorge",     LastName = "Herrera",  Email = "jorge.herrera@correo.com",   Phone = null,         MemberCode = "MBR-20240101-1005", IsActive = false, CreatedAt = DateTime.UtcNow }
            );
            await context.SaveChangesAsync();
        }

        if (!context.Loans.Any())
        {
            var carlos   = context.Members.First(m => m.MemberCode == "MBR-20240101-1001");
            var ana      = context.Members.First(m => m.MemberCode == "MBR-20240101-1002");
            var luis     = context.Members.First(m => m.MemberCode == "MBR-20240101-1003");
            var sapiens  = context.Books.First(b => b.ISBN == "978-0-06-231609-7");
            var cleanCode = context.Books.First(b => b.ISBN == "978-0-13-235088-4");
            var fundacion = context.Books.First(b => b.ISBN == "978-0-553-29335-7");

            context.Loans.AddRange(
                new Loan { BookId = sapiens.Id,   MemberId = carlos.Id, LoanDate = DateTime.UtcNow.AddDays(-5),  DueDate = DateTime.UtcNow.AddDays(9),   Status = LoanStatus.Active,   FineAmount = 0,    CreatedAt = DateTime.UtcNow },
                new Loan { BookId = cleanCode.Id, MemberId = ana.Id,    LoanDate = DateTime.UtcNow.AddDays(-20), DueDate = DateTime.UtcNow.AddDays(-6),  ReturnDate = DateTime.UtcNow.AddDays(-7), Status = LoanStatus.Returned, FineAmount = 0, CreatedAt = DateTime.UtcNow },
                new Loan { BookId = fundacion.Id, MemberId = luis.Id,   LoanDate = DateTime.UtcNow.AddDays(-30), DueDate = DateTime.UtcNow.AddDays(-16), Status = LoanStatus.Overdue,  FineAmount = 8000, CreatedAt = DateTime.UtcNow }
            );
            await context.SaveChangesAsync();
        }
    }
}
