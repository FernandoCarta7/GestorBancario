using PrestamoBancario.Domain.Entities;

namespace PrestamoBancario.Domain.Ports;

public interface IPrestamoRepository
{
    Task<Prestamo?> ObtenerPorIdAsync(Guid id);
    Task<IEnumerable<Prestamo>> ObtenerPorUsuarioAsync(Guid usuarioId);
    Task CrearAsync(Prestamo prestamo);
    Task ActualizarAsync(Prestamo prestamo);
}