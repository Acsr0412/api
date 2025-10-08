using System.Collections.Generic;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger (solo en desarrollo)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Inventario v1");
        c.RoutePrefix = "swagger";
    });
}

// Archivos estáticos (interfaz web)
app.UseDefaultFiles();
app.UseStaticFiles();

// ========================================
// 🔹 Datos simulados (sin base de datos)
// ========================================
var productos = new[]
{
    new { CodigoBarra = "0091003001383", Referencia = "ABS 1383", Nombre = "MAZEX ABS 1383 CAMISA MANGA CORTA CABALLERO T:STD SURTIDOS", PrecioMayor = 1172.2069, PrecioDetal = 146525.8621 },
    new { CodigoBarra = "012044038840", Referencia = "OLD-8840", Nombre = "OLD SPICE O-D8840 D, FRESH 85G BARRA T:STD SURTIDOS", PrecioMayor = 219.7931, PrecioDetal = 219.7931 },
    new { CodigoBarra = "012044038888", Referencia = "OLD-8888", Nombre = "OLD SPICE O-D8888 D, ORIGINAL 85G BARRA T:STD SURTIDOS", PrecioMayor = 219.7931, PrecioDetal = 219.7931 },
    new { CodigoBarra = "012044038918", Referencia = "OLD-8919", Nombre = "OLD SPICE O-D8918 D, PURE SPORT 85G BARRA T:STD SURTIDOS", PrecioMayor = 219.7931, PrecioDetal = 219.7931 },
    new { CodigoBarra = "022200940207", Referencia = "S-D0207", Nombre = "SPEED STICK S-D0207 D, REGULAR 51G BARRA T:STD SURTIDOS", PrecioMayor = 293.0517, PrecioDetal = 293.0517 },
    new { CodigoBarra = "022200940214", Referencia = "S-D0214", Nombre = "SPEED STICK S-D0214 D, FRESH 51G BARRA T:STD SURTIDOS", PrecioMayor = 293.0517, PrecioDetal = 293.0517 },
    new { CodigoBarra = "022200940221", Referencia = "S-D0221", Nombre = "SPEED STICK S-D0221 D,B POWER FRESH 51G BARRA T:STD SURTIDOS", PrecioMayor = 293.0517, PrecioDetal = 293.0517 },
    new { CodigoBarra = "022200940238", Referencia = "S-D0238", Nombre = "SPEED STICK S-D0238 D, OCEAN SURF 51G BARRA T:STD SURTIDOS", PrecioMayor = 293.0517, PrecioDetal = 293.0517 },
    new { CodigoBarra = "022200940245", Referencia = "S-D0245", Nombre = "SPEED STICK S-D0245 D,B COOL FRESH 51G BARRA T:STD SURTIDOS", PrecioMayor = 293.0517, PrecioDetal = 293.0517 },
    new { CodigoBarra = "022200940252", Referencia = "S-D0252", Nombre = "SPEED STICK S-D0252 D,B COOL CLEAN 51G BARRA T:STD SURTIDOS", PrecioMayor = 293.0517, PrecioDetal = 293.0517 },
    new { CodigoBarra = "022200957113", Referencia = "D-S7113", Nombre = "SPEED STICK D-S7113 DESODORANTE EN BARRA 51G T:STD SURTIDOS", PrecioMayor = 439.5776, PrecioDetal = 351.6638 },
    new { CodigoBarra = "022200962179", Referencia = "D2179", Nombre = "LADY SPEED STICK L-D2179 D FRESH FUSION 50ML T:STD SURTIDOS", PrecioMayor = 322.3534, PrecioDetal = 263.75 },
    new { CodigoBarra = "022200962902", Referencia = "L-D2902", Nombre = "LADY SPEED STICK L-D2902 SPRING BLOSSOM 39,6G T:STD SURTIDOS", PrecioMayor = 439.5776, PrecioDetal = 351.6638 },
    new { CodigoBarra = "022200962995", Referencia = "L-D2995", Nombre = "LADY SPEED STICK L-D2995 SHOWER FRESH 39,6G T:STD SURTIDOS", PrecioMayor = 439.5776, PrecioDetal = 351.6638 },
    new { CodigoBarra = "022200963435", Referencia = "L-D3435", Nombre = "LADY SPEED STICK L-D3435 WILD FREESIA 39,6G T:STD SURTIDOS", PrecioMayor = 439.5776, PrecioDetal = 351.6638 },
    new { CodigoBarra = "022200963442", Referencia = "L-D3442", Nombre = "LADY SPEED STICK L-D3442 DESODORANTE B POWDER FRESH 1,4OZ T:STD SURTIDOS", PrecioMayor = 439.5776, PrecioDetal = 351.6638 },
    new { CodigoBarra = "022200963695", Referencia = "L-D3695", Nombre = "LADY SPEED STICK L-D3695 DINVISIBLE DRY 39,6G T:STD SURTIDOS", PrecioMayor = 439.5776, PrecioDetal = 351.6638 }
};

// ========================================
// 🔹 Endpoint de búsqueda
// ========================================
app.MapGet("/api/inventario/buscar", (string codigo) =>
{
    var resultado = productos
        .Where(p => p.CodigoBarra == codigo)
        .ToList();

    return resultado.Any()
        ? Results.Ok(resultado)
        : Results.NotFound(new { mensaje = "Producto no encontrado." });
});

// Ejecutar aplicación
app.Run();
