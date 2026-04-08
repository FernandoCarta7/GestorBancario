namespace PrestamoBancario.Application.DTOs;

public class SolicitarPrestamoDto
{
    public decimal Monto { get; set; }
    public int PlazoMeses { get; set; }
    public Guid UsuarioId { get; set; }
}