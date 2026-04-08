using PrestamoBancario.Domain.Entities;

namespace PrestamoBancario.Domain.Ports;

public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorIdAsync(Guid id);
    Task<Usuario?> ObtenerPorEmailAsync(string email);
    Task CrearAsync(Usuario usuario);
    Task<IEnumerable<Usuario>> ObtenerTodosAsync();
    
}