using AutoMapper;
using Librium.API.DTOs.Request;
using Librium.API.DTOs.Response;
using Librium.Domain.Entities;

namespace Librium.API.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Author
        CreateMap<AuthorRequestDTO, Author>();
        CreateMap<Author, AuthorResponseDTO>();

        // Category
        CreateMap<CategoryRequestDTO, Category>();
        CreateMap<Category, CategoryResponseDTO>();

        // Book
        CreateMap<BookRequestDTO, Book>();
        CreateMap<Book, BookResponseDTO>()
            .ForMember(dest => dest.AuthorName,
                opt => opt.MapFrom(src => src.Author != null
                    ? $"{src.Author.FirstName} {src.Author.LastName}"
                    : string.Empty))
            .ForMember(dest => dest.CategoryName,
                opt => opt.MapFrom(src => src.Category != null
                    ? src.Category.Name
                    : string.Empty));

        // Member
        CreateMap<MemberRequestDTO, Member>();
        CreateMap<Member, MemberResponseDTO>();

        // Loan
        CreateMap<LoanRequestDTO, Loan>();
        CreateMap<Loan, LoanResponseDTO>()
            .ForMember(dest => dest.BookTitle,
                opt => opt.MapFrom(src => src.Book != null ? src.Book.Title : string.Empty))
            .ForMember(dest => dest.BookISBN,
                opt => opt.MapFrom(src => src.Book != null ? src.Book.ISBN : string.Empty))
            .ForMember(dest => dest.MemberName,
                opt => opt.MapFrom(src => src.Member != null
                    ? $"{src.Member.FirstName} {src.Member.LastName}"
                    : string.Empty))
            .ForMember(dest => dest.MemberCode,
                opt => opt.MapFrom(src => src.Member != null ? src.Member.MemberCode : string.Empty));
    }
}
