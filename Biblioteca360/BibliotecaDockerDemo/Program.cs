var builder = WebApplication.CreateBuilder(args);


var app = builder.Build();

// Página principal
app.MapGet("/", () => new
{
    aplicacion = "Biblioteca360",
    //mensaje = "Aplicacion ejecutandose correctamente"
    mensaje = "Biblioteca360 version 2.0"
});

// Comprobar el estado de la aplicación
app.MapGet("/salud", () =>
    Results.Ok(new
    {
        estado = "OK"
    })
);

// Iniciar el servidor
app.Run();
