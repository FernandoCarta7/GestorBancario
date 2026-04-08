using PrestamoBancario.Domain.Ports;

namespace PrestamoBancario.Application.UseCases;

public class RechazarPrestamoUseCase
{
    private readonly IPrestamoRepository _repo;

    public RechazarPrestamoUseCase(IPrestamoRepository repo)
    {
        _repo = repo;
    }

    public async Task Ejecutar(Guid prestamoId)
    {
        var prestamo = await _repo.ObtenerPorIdAsync(prestamoId)
                       ?? throw new Exception("Préstamo no encontrado");

        prestamo.Rechazar();

        await _repo.ActualizarAsync(prestamo);
    }
}