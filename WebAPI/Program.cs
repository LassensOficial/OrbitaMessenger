using Microsoft.EntityFrameworkCore;
using Application.Commands.UserCommands;
using Application.Interfaces.UserInterface;
using Application.Interfaces.SessionKey;
using Application.Commands.MessageCommand;
using Microsoft.AspNetCore.SignalR;
using Infrastructure.ConnectionHub;
using Application.Commands.ChatCommands;
using Application.Interfaces.Image;
using Infrastructure.Storage.Image;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Environment.IsDevelopment()
    ? builder.Configuration.GetConnectionString("TestLocal")
    : builder.Configuration.GetConnectionString("VPS");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddCors(options => options.AddPolicy("AllowAll", p =>
    p.SetIsOriginAllowed(_ => true)
     .AllowAnyHeader()
     .AllowAnyMethod()
     .AllowCredentials()));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISessionKeyRepository, SessionKeyRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IImageGenerator, GenerateImage>();
builder.Services.AddScoped<IChatRepository, ChatRepository>();
builder.Services.AddScoped<IStorageService, StorageService>();

builder.Services.AddSingleton<IUserIdProvider, GetCurrentIdUser>();
builder.Services.AddTransient<ISessionKey, GenerateSessionKey>();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(RegisterUserCommand).Assembly);
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSignalR();

var app = builder.Build();

// Автоматически применяем миграции EF Core при запуске контейнера
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "DotNetMessenger API v1");
});

app.UseCors("AllowAll");

app.MapControllers();
app.MapHub<ConnectionHub>("/connectionSignalR");

app.Run();