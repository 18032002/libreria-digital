using System.ComponentModel.DataAnnotations;

namespace LibreriaDigital.DTOs;

public class BookCreateDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    public string Author { get; set; } = string.Empty;
    
    [Required]
    public int PublicationYear { get; set; }
    
    public string? CoverImageUrl { get; set; }
}

public class BookUpdateDto
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public int? PublicationYear { get; set; }
    public string? CoverImageUrl { get; set; }
    public int? Rating { get; set; }
    public string? Review { get; set; }
}

public class BookResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public string? CoverImageUrl { get; set; }
    public int? Rating { get; set; }
    public string? Review { get; set; }
}