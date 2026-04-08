using Microsoft.EntityFrameworkCore;
using PrestamoBancario.Domain.Entities;
using PrestamoBancario.Domain.Ports;

namespace PrestamoBancario.Infrastructure.Persistence.Repositories;

public class PrestamoRepository : IPrestamoRepository
{
    private readonly AppDbContext _context;

    public PrestamoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task CrearAsync(Prestamo prestamo)
    {
        await _context.Prestamos.AddAsync(prestamo);
        await _context.SaveChangesAsync();
    }

    public async Task<Prestamo?> ObtenerPorIdAsync(Guid id)
    {
        return await _context.Prestamos.FindAsync(id);
    }

    public async Task<IEnumerable<Prestamo>> ObtenerPorUsuarioAsync(Guid usuarioId)
    {
        return await _context.Prestamos
            .Where(p => p.UsuarioId == usuarioId)
            .ToListAsync();
    }

    public async Task ActualizarAsync(Prestamo prestamo)
    {
        _context.Prestamos.Update(prestamo);
        await _context.SaveChangesAsync();
    }
}