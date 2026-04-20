
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibreriaDigital.Models;

public class User
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [JsonIgnore]
    public string PasswordHash { get; set; } = string.Empty;
    
    // Relación: un usuario tiene muchos libros
    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}