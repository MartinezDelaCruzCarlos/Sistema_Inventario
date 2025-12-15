using Microsoft.EntityFrameworkCore;
using QasoSystem; // <--- TU NAMESPACE (Asegúrate que sea el correcto)

var builder = WebApplication.CreateBuilder(args);

// 1. BASE DE DATOS
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. CORS (PERMITIR TODO)
// Definimos la política aquí
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo",
        b => b.AllowAnyOrigin()   // Acepta solicitudes de Live Server (127.0.0.1:5500)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddControllers();

var app = builder.Build();

// -------------------------------------------------------------
// EL ORDEN AQUÍ ES SAGRADO (NO LO MUEVAS)
// -------------------------------------------------------------

// Si tienes "app.UseHttpsRedirection();", QUÍTALO o COMENTALO con //
// app.UseHttpsRedirection(); <--- A veces esto causa error en local, mejor quitarlo por ahora.

app.UseCors("PermitirTodo"); // <--- ESTO DEBE IR ANTES DE MapControllers

app.UseAuthorization();

app.MapControllers();

app.Run();