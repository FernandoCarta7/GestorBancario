using PrestamoBancario.Domain.Entities;
using PrestamoBancario.Domain.Ports;

namespace PrestamoBancario.API.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioRepository _usuarioRepo;

    public UsuariosController(IUsuarioRepository usuarioRepo)
    {
        _usuarioRepo = usuarioRepo;
    }
/**
    // ✅ Crear usuario
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearUsuarioDto dto)
    {
        var existente = await _usuarioRepo.ObtenerPorEmailAsync(dto.Email);

        if (existente != null)
            return BadRequest("El email ya está registrado");

        var usuario = new Usuario(
            dto.Nombre,
            dto.Email,
            dto.Password, // ⚠️ luego debes hashearlo
            dto.Rol
        );

        await _usuarioRepo.CrearAsync(usuario);

        return Ok(usuario.Id);
    }

    // ✅ Obtener usuario por ID
    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(Guid id)
    {
        var usuario = await _usuarioRepo.ObtenerPorIdAsync(id);

        if (usuario == null)
            return NotFound("Usuario no encontrado");

        return Ok(usuario);
    }**/

    // ✅ Obtener todos los usuarios
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var usuarios = await _usuarioRepo.ObtenerTodosAsync();
        return Ok(usuarios);
    }
}