using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureApi.Data;
using SecureApi.Data;
using SecureApi.DTOs;
using SecureApi.Models;


[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public RolesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetRoles()
    {
        var roles = await _context.Roles.ToListAsync();
        return Ok(roles);
    }

    [HttpPost]
    public async Task<IActionResult> AddRole(RoleCreateDto roleDto)
    {
        if (string.IsNullOrWhiteSpace(roleDto.Name))
            return BadRequest(new { message = "El nombre del rol es requerido." });

        var role = new Role { Name = roleDto.Name };

        _context.Roles.Add(role);
        await _context.SaveChangesAsync();

        return Ok(role);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRole(int id)
    {
        var role = await _context.Roles.FindAsync(id);
        if (role == null)
            return NotFound(new { message = "Rol no encontrado." });

        _context.Roles.Remove(role);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Rol eliminado correctamente." });
    }
}
