
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibreriaDigital.Models;

public class Book
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string Author { get; set; } = string.Empty;
    
    [Required]
    [Range(1000, 2026)]
    public int PublicationYear { get; set; }
    
    [Url]
    public string? CoverImageUrl { get; set; }
    
    [Range(1, 5)]
    public int? Rating { get; set; }
    
    [MaxLength(1000)]
    public string? Review { get; set; }
    
    // Clave foránea
    public int UserId { get; set; }
    
    [JsonIgnore]
    public virtual User? User { get; set; }
}