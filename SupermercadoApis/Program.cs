var builder = WebApplication.CreateBuilder(args);

// 👉 Agregar soporte para controllers
builder.Services.AddControllers();

// 👉 Swagger (interfaz para probar API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Opcional (puedes dejarlo o quitarlo)
app.UseHttpsRedirection();

// 👉 MAPEAR CONTROLLERS (ESTO ES LO MÁS IMPORTANTE)
app.MapControllers();

app.Run();