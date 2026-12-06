using Actuator.Controller.DTO;
using Actuator.Controller.Services;
using Actuator.Core.Abstractions;
using Actuator.Core.Control;
using Actuator.Infrastructure.Actuators;
using Actuator.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Регистрация зависимостей
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=actuator.db";
builder.Services.AddSingleton<IDeviceStateRepository>(sp => new SqliteDeviceStateRepository(connectionString));
builder.Services.AddSingleton<DoorStateMachine>();
builder.Services.AddSingleton<IActuator, GpioRelayController>(); // Или RelayController (эмулятор)
builder.Services.AddHostedService<DeviceMonitorService>();

builder.Services.AddCors(options => options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();
app.UseCors("AllowAll");

/// <summary>
/// Открыть дверь по команде (вызывается с дашборда).
/// </summary>
/// <param name="req">DTO-запрос с ID пользователя.</param>
/// <param name="actuator">Физическое устройство.</param>
/// <param name="repo">Репозиторий состояния.</param>
/// <param name="sm">Машина состояний.</param>
/// <returns>Результат выполнения запроса.</returns>
app.MapPost("/api/open", async (OpenDoorRequest req, IActuator actuator, IDeviceStateRepository repo, DoorStateMachine sm) =>
{
    var state = await repo.GetAsync();
    try
    {
        var newState = sm.Open(state, req.UserId ?? Guid.NewGuid());
        await actuator.OpenAsync();
        await repo.SaveAsync(newState);
        return Results.Ok(new { status = "opened" });
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

/// <summary>
/// Получить текущее состояние двери.
/// </summary>
/// <param name="repo">Репозиторий состояния.</param>
/// <returns>Объект состояния в JSON.</returns>
app.MapGet("/api/state", async (IDeviceStateRepository repo) =>
    Results.Ok(await repo.GetAsync()));

app.Run();