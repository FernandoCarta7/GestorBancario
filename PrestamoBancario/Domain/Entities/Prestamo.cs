using PrestamoBancario.Domain.Enums;

namespace PrestamoBancario.Domain.Entities;

public class Prestamo
{
    public Guid Id { get; private set; }
    public decimal Monto { get; private set; }
    public int PlazoMeses { get; private set; }

    public EstadoPrestamo Estado { get; private set; }

    public DateTime FechaSolicitud { get; private set; }
    public DateTime? FechaDecision { get; private set; }

    public Guid UsuarioId { get; private set; }

    public Prestamo(decimal monto, int plazoMeses, Guid usuarioId)
    {
        Id = Guid.NewGuid();
        Monto = monto;
        PlazoMeses = plazoMeses;
        UsuarioId = usuarioId;

        Estado = EstadoPrestamo.Pendiente;
        FechaSolicitud = DateTime.UtcNow;
    }

    public void Aprobar()
    {
        if (Estado != EstadoPrestamo.Pendiente)
            throw new InvalidOperationException("El préstamo ya fue procesado");

        Estado = EstadoPrestamo.Aprobado;
        FechaDecision = DateTime.UtcNow;
    }

    public void Rechazar()
    {
        if (Estado != EstadoPrestamo.Pendiente)
            throw new InvalidOperationException("El préstamo ya fue procesado");

        Estado = EstadoPrestamo.Rechazado;
        FechaDecision = DateTime.UtcNow;
    }
}