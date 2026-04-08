

using Microsoft.EntityFrameworkCore;
using PrestamoBancario.Domain.Ports;
using PrestamoBancario.Infrastructure;
using PrestamoBancario.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Agregar servicios de controllers
builder.Services.AddControllers();

// 🔹 Swagger (para probar la API fácilmente)
builder.Services.AddEndpointsApiExplorer();


// 🔹 DbContext (SQL Server)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔹 Inyección de dependencias (Repositories)
builder.Services.AddScoped<IPrestamoRepository, PrestamoRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

var app = builder.Build();



// 🔹 HTTPS
app.UseHttpsRedirection();

// 🔹 Autorización (luego servirá para JWT)
app.UseAuthorization();

// 🔹 Mapear controllers
app.MapControllers();

app.Run();