using PrestamoBancario.Domain.Ports;

namespace PrestamoBancario.Application.UseCases;

public class AprobarPrestamoUseCase
{
    private readonly IPrestamoRepository _repo;

    public AprobarPrestamoUseCase(IPrestamoRepository repo)
    {
        _repo = repo;
    }

    public async Task Ejecutar(Guid prestamoId)
    {
        var prestamo = await _repo.ObtenerPorIdAsync(prestamoId)
                       ?? throw new Exception("Préstamo no encontrado");

        prestamo.Aprobar();

        await _repo.ActualizarAsync(prestamo);
    }
}