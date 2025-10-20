using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using UserManagement.Exceptions;
using UserManagement.Features.Books.DTOS;
using UserManagement.Persistence;

namespace UserManagement.Features.Books;

public class CreateBookHandler : IRequestHandler<CreateBookProfileRequest, BookProfileDto>
{
    private readonly UserManagementContext _context;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CreateBookHandler> _logger;

    public CreateBookHandler(UserManagementContext context, IMapper mapper, IMemoryCache cache, ILogger<CreateBookHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _cache = cache;
        _logger = logger;
    }

    public async Task<BookProfileDto> Handle(CreateBookProfileRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Book creation started for: {Title} by {Author}", request.Title, request.Author);

        // Verificar unicidad del ISBN
        var existingBook = await _context.Books
            .FirstOrDefaultAsync(b => b.ISBN == request.Isbn, cancellationToken);

        if (existingBook != null)
        {
            _logger.LogWarning("ISBN {ISBN} already exists in the system", request.Isbn);
            throw new ValidationException($"Book with ISBN {request.Isbn} already exists");
        }

        // Mapear y crear el libro
        var book = _mapper.Map<Book>(request);
        _context.Books.Add(book);
        await _context.SaveChangesAsync(cancellationToken);

        // Invalidar cache
        _cache.Remove("all_books");

        // Mapear a DTO y retornar
        var result = _mapper.Map<BookProfileDto>(book);
        
        _logger.LogInformation("Book created successfully: {Title} with ID {Id}", book.Title, book.Id);
        return result;
    }
}
