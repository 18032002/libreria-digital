using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibreriaDigital.Data;
using LibreriaDigital.DTOs;
using LibreriaDigital.Models;

namespace LibreriaDigital.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    
    public AuthController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register(UserCreateDto userDto)
    {
        // Verificar si el email ya existe
        if (await _context.Users.AnyAsync(u => u.Email == userDto.Email))
            return BadRequest(new { message = "El email ya está registrado" });
        
        var user = new User
        {
            FirstName = userDto.FirstName,
            LastName = userDto.LastName,
            Email = userDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDto.Password)
        };
        
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        
        return Ok(new { message = "Usuario registrado exitosamente", userId = user.Id });
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
        
        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            return Unauthorized(new { message = "Credenciales inválidas" });
        
        return Ok(new { userId = user.Id, message = "Login exitoso" });
    }
}

public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
