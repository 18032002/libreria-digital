using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibreriaDigital.Data;
using LibreriaDigital.DTOs;
using LibreriaDigital.Models;

namespace LibreriaDigital.Controllers;

[ApiController]
[Route("api/users/{userId}/[controller]")]
public class BooksController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    
    public BooksController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetUserBooks(int userId)
    {
        var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
            return NotFound(new { message = "Usuario no encontrado" });
        
        var books = await _context.Books
            .Where(b => b.UserId == userId)
            .Select(b => new BookResponseDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                PublicationYear = b.PublicationYear,
                CoverImageUrl = b.CoverImageUrl,
                Rating = b.Rating,
                Review = b.Review
            })
            .ToListAsync();
        
        return Ok(books);
    }
    
    [HttpPost]
    public async Task<IActionResult> AddBook(int userId, BookCreateDto bookDto)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return NotFound(new { message = "Usuario no encontrado" });
        
        var book = new Book
        {
            Title = bookDto.Title,
            Author = bookDto.Author,
            PublicationYear = bookDto.PublicationYear,
            CoverImageUrl = bookDto.CoverImageUrl,
            UserId = userId
        };
        
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        
        return Ok(new { message = "Libro agregado exitosamente", bookId = book.Id });
    }
    
    [HttpGet("{bookId}")]
    public async Task<IActionResult> GetBook(int userId, int bookId)
    {
        var book = await _context.Books
            .FirstOrDefaultAsync(b => b.Id == bookId && b.UserId == userId);
        
        if (book == null)
            return NotFound(new { message = "Libro no encontrado" });
        
        return Ok(new BookResponseDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            PublicationYear = book.PublicationYear,
            CoverImageUrl = book.CoverImageUrl,
            Rating = book.Rating,
            Review = book.Review
        });
    }
    
    [HttpPut("{bookId}")]
    public async Task<IActionResult> UpdateBook(int userId, int bookId, BookUpdateDto bookDto)
    {
        var book = await _context.Books
            .FirstOrDefaultAsync(b => b.Id == bookId && b.UserId == userId);
        
        if (book == null)
            return NotFound(new { message = "Libro no encontrado" });
        
        if (!string.IsNullOrEmpty(bookDto.Title))
            book.Title = bookDto.Title;
        
        if (!string.IsNullOrEmpty(bookDto.Author))
            book.Author = bookDto.Author;
        
        if (bookDto.PublicationYear.HasValue)
            book.PublicationYear = bookDto.PublicationYear.Value;
        
        if (bookDto.CoverImageUrl != null)
            book.CoverImageUrl = bookDto.CoverImageUrl;
        
        if (bookDto.Rating.HasValue)
            book.Rating = bookDto.Rating.Value;
        
        if (bookDto.Review != null)
            book.Review = bookDto.Review;
        
        await _context.SaveChangesAsync();
        return Ok(new { message = "Libro actualizado exitosamente" });
    }
    
    [HttpDelete("{bookId}")]
    public async Task<IActionResult> DeleteBook(int userId, int bookId)
    {
        var book = await _context.Books
            .FirstOrDefaultAsync(b => b.Id == bookId && b.UserId == userId);
        
        if (book == null)
            return NotFound(new { message = "Libro no encontrado" });
        
        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Libro eliminado exitosamente" });
    }
}

