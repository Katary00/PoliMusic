using Microsoft.EntityFrameworkCore;
using MicroserviceControllerSongV5.Data;

var builder = WebApplication.CreateBuilder(args);

// Registrar servicios de API basados en Controllers.
// Esto habilita atribuciones [ApiController] y rutas por convención.
builder.Services.AddControllers();

// Configurar Swagger/OpenAPI para documentar y probar la API.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar el DbContext de EF Core para SQL Server usando la cadena de conexión en appsettings.json.
// Usa AddDbContext para que EF cree una instancia por solicitud (scoped) y se inyecte en los controladores.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

var app = builder.Build();

// Pipeline HTTP: Swagger solo en Desarrollo, HTTPS y Controllers.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

// Mapea los endpoints basados en controllers.
app.MapControllers();

app.Run();
