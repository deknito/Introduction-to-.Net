using AutoMapper;
using UserManagement.Features.Books;
using UserManagement.Features.Books.DTOS;

namespace UserManagement.Common.Mapping;

public class AdvancedBookMappingProfile : Profile
{
    public AdvancedBookMappingProfile()
    {
        // Map CreateBookProfileRequest to Book
        CreateMap<CreateBookProfileRequest, Book>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => src.StockQuantity > 0))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        // Map Book to BookProfileDto with custom resolvers
        CreateMap<Book, BookProfileDto>()
            .ForMember(dest => dest.CategoryDisplayName, opt => opt.MapFrom<CategoryDisplayResolver>())
            .ForMember(dest => dest.FormattedPrice, opt => opt.MapFrom<PriceFormatterResolver>())
            .ForMember(dest => dest.PublishedAge, opt => opt.MapFrom<PublishedAgeResolver>())
            .ForMember(dest => dest.AuthorInitials, opt => opt.MapFrom<AuthorInitialsResolver>())
            .ForMember(dest => dest.AvailabilityStatus, opt => opt.MapFrom<AvailabilityStatusResolver>());
    }
}

// Custom resolvers - poner después de la clase principal
public class CategoryDisplayResolver : IValueResolver<Book, BookProfileDto, string>
{
    public string Resolve(Book source, BookProfileDto destination, string destMember, ResolutionContext context)
    {
        return source.Category switch
        {
            BookCategory.Fiction => "Fiction & Literature",
            BookCategory.NonFiction => "Non-Fiction",
            BookCategory.Technical => "Technical & Professional",
            BookCategory.Children => "Children's Books",
            _ => "Uncategorized"
        };
    }
}

public class PriceFormatterResolver : IValueResolver<Book, BookProfileDto, string>
{
    public string Resolve(Book source, BookProfileDto destination, string destMember, ResolutionContext context)
    {
        return source.Price.ToString("C2");
    }
}

public class PublishedAgeResolver : IValueResolver<Book, BookProfileDto, string>
{
    public string Resolve(Book source, BookProfileDto destination, string destMember, ResolutionContext context)
    {
        var days = (DateTime.UtcNow - source.PublishedDate).Days;
        
        if (days < 30) return "New Release";
        if (days < 365) return $"{days / 30} months old";
        if (days < 1825) return $"{days / 365} years old";
        
        return "Classic";
    }
}

public class AuthorInitialsResolver : IValueResolver<Book, BookProfileDto, string>
{
    public string Resolve(Book source, BookProfileDto destination, string destMember, ResolutionContext context)
    {
        if (string.IsNullOrEmpty(source.Author))
            return "?";
            
        var names = source.Author.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        
        if (names.Length >= 2)
            return $"{names[0][0]}{names[^1][0]}".ToUpper();
            
        return names[0][0].ToString().ToUpper();
    }
}

public class AvailabilityStatusResolver : IValueResolver<Book, BookProfileDto, string>
{
    public string Resolve(Book source, BookProfileDto destination, string destMember, ResolutionContext context)
    {
        if (!source.IsAvailable) return "Out of Stock";
        if (source.StockQuantity == 0) return "Unavailable";
        if (source.StockQuantity == 1) return "Last Copy";
        if (source.StockQuantity <= 5) return "Limited Stock";
        
        return "In Stock";
    }
}