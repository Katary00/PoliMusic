using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Data;

var builder = WebApplication.CreateBuilder(args);

// Registrar servicios de API basados en Controllers.
// Esto habilita el uso de [ApiController] y rutas por convención.
builder.Services.AddControllers();

// Configurar Swagger/OpenAPI para documentar y probar la API.
// Swagger proporciona una interfaz web interactiva para probar endpoints.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar el DbContext de EF Core para SQL Server.
// La cadena de conexión se lee desde appsettings.json.
// AddDbContext registra el contexto con alcance Scoped (una instancia por solicitud HTTP).
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

var app = builder.Build();

// Pipeline HTTP: configurar middleware en el orden correcto.
// En desarrollo, habilitar Swagger UI para probar la API.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirigir HTTP a HTTPS automáticamente
app.UseHttpsRedirection();

// Middleware de autorización (preparado para futuros requerimientos de seguridad)
app.UseAuthorization();

// Mapear los controladores a rutas HTTP
// Los endpoints se descubren automáticamente por convención
app.MapControllers();

app.Run();
