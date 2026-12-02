
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// 1. CONFIGURACIÓN DE SERVICIOS
// ============================================

// Registrar los controladores de la API REST.
builder.Services.AddControllers();

// Obtener y validar la cadena de conexión.
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión DefaultConnection.");

// Configurar Entity Framework Core con PostgreSQL.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Configurar CORS para permitir peticiones desde Angular.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configurar Swagger y OpenAPI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ============================================
// 2. CONSTRUCCIÓN DE LA APLICACIÓN
// ============================================

var app = builder.Build();

// ============================================
// 3. CONFIGURACIÓN DEL PIPELINE HTTP
// ============================================

// Habilitar Swagger en el entorno de desarrollo.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redireccionar las peticiones HTTP a HTTPS.
app.UseHttpsRedirection();

// Configurar el enrutamiento.
app.UseRouting();

// Aplicar la política CORS para Angular.
app.UseCors("AllowAngular");

// Habilitar la autorización.
app.UseAuthorization();

// Mapear los endpoints de los controladores.
app.MapControllers();

// ============================================
// 4. INICIAR LA APLICACIÓN
// ============================================

app.Run();
