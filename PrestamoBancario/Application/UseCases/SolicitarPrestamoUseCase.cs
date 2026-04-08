

using PrestamoBancario.Application.DTOs;
using PrestamoBancario.Domain.Entities;
using PrestamoBancario.Domain.Ports;

namespace PrestamoBancario.Application.UseCases;

public class SolicitarPrestamoUseCase 
{
    private readonly IPrestamoRepository _prestamoRepo;

    public SolicitarPrestamoUseCase(IPrestamoRepository prestamoRepo)
    {
        _prestamoRepo = prestamoRepo;
    }

    public async Task<Guid> Ejecutar(SolicitarPrestamoDto dto)
    {
        var prestamo = new Prestamo(dto.Monto, dto.PlazoMeses, dto.UsuarioId);

        await _prestamoRepo.CrearAsync(prestamo);

        return prestamo.Id;
    }
}