using OrderSystem.Api;
using OrderSystem.Services;
using OrderSystem.FIX;

var builder = WebApplication.CreateBuilder(args);

// Adicionar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Registrar serviços
builder.Services.AddSingleton<IAcumuladorOdem, AcumuladorOdem>();
builder.Services.AddSingleton<INotificadorOdem, NotificadorConsoleOdem>();
builder.Services.AddScoped<IGeradorOdem, GeradorOdem>();

// Registrar serviços FIX
builder.Services.AddSingleton<FIXApplication>();
builder.Services.AddHostedService<FIXServerService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ativar Swagger em todos os ambientes
app.UseSwagger();
app.UseSwaggerUI();

// Ativar CORS
app.UseCors("AllowAll");

// Servir arquivos estáticos e usar index.html como padrão
app.UseDefaultFiles();
app.UseStaticFiles();

// Não forçar HTTPS em desenvolvimento
if (!app.Environment.IsDevelopment())
{
    // app.UseHttpsRedirection(); // Desativado para permitir acesso HTTP
}

app.MapControllers();
app.Run();
