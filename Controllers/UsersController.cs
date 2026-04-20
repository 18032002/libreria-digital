using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibreriaDigital.Data;
using LibreriaDigital.DTOs;
using LibreriaDigital.Models;

namespace LibreriaDigital.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    
    public UsersController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _context.Users
            .Select(u => new UserResponseDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email
            })
            .ToListAsync();
        
        return Ok(users);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return NotFound(new { message = "Usuario no encontrado" });
        
        return Ok(new UserResponseDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email
        });
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UserUpdateDto userDto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return NotFound(new { message = "Usuario no encontrado" });
        
        if (!string.IsNullOrEmpty(userDto.FirstName))
            user.FirstName = userDto.FirstName;
        
        if (!string.IsNullOrEmpty(userDto.LastName))
            user.LastName = userDto.LastName;
        
        if (!string.IsNullOrEmpty(userDto.Email))
            user.Email = userDto.Email;
        
        await _context.SaveChangesAsync();
        return Ok(new { message = "Usuario actualizado exitosamente" });
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return NotFound(new { message = "Usuario no encontrado" });
        
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Usuario eliminado exitosamente" });
    }
}
