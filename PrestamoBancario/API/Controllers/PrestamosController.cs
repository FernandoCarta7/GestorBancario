using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PrestamoBancario.Application.DTOs;
using PrestamoBancario.Application.UseCases;

namespace PrestamoBancario.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PrestamosController : ControllerBase
{
    private readonly SolicitarPrestamoUseCase _solicitar;
    private readonly AprobarPrestamoUseCase _aprobar;
    private readonly RechazarPrestamoUseCase _rechazar;

    public PrestamosController(
        SolicitarPrestamoUseCase solicitar,
        AprobarPrestamoUseCase aprobar,
        RechazarPrestamoUseCase rechazar)
    {
        _solicitar = solicitar;
        _aprobar = aprobar;
        _rechazar = rechazar;
    }
    
   

    [HttpPost]
    public async Task<IActionResult> Solicitar(SolicitarPrestamoDto dto)
    {
        var id = await _solicitar.Ejecutar(dto);
        return Ok(id);
    }

    [HttpPost("{id}/aprobar")]
    public async Task<IActionResult> Aprobar(Guid id)
    {
        await _aprobar.Ejecutar(id);
        return Ok();
    }

    [HttpPost("{id}/rechazar")]
    public async Task<IActionResult> Rechazar(Guid id)
    {
        await _rechazar.Ejecutar(id);
        return Ok();
    }
}