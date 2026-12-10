using Actuator.Controller.DTO;
using Actuator.Core.Services;
using Actuator.Core.Abstractions;
using Actuator.Core.Control;
using Actuator.Infrastructure.Actuators;
using Actuator.Infrastructure.Persistence;
using Actuator.Infrastructure.Sensors;

var builder = WebApplication.CreateBuilder(args);

// Регистрация зависимостей
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=actuator.db";
var useRealGpio = builder.Configuration.GetValue<bool>("ActuatorSettings:UseRealGpio");
builder.Services.AddSingleton<IDeviceStateRepository>(sp => new SqliteDeviceStateRepository(connectionString));
builder.Services.AddSingleton<DoorStateMachine>();
//builder.Services.AddHostedService<DeviceMonitorService>();

// Регистрация сервисов для управления дверью
builder.Services.AddSingleton<IDoorSensor, SimulatedDoorSensor>();
builder.Services.AddSingleton<DoorService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

if (useRealGpio)
{
    // Включаем реальный GPIO (только для Raspberry Pi)
    builder.Services.AddSingleton<IActuator, GpioRelayController>();
}
else
{
    // Включаем эмулятор для разработки на ПК
    builder.Services.AddSingleton<IActuator, RelayController>();
}

var app = builder.Build();
app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

/// <summary>
/// Middleware для проверки наличия токена авторизации.
/// </summary>
app.Use(async (context, next) =>
{
    // Пропускаем Swagger и GET-запросы (для удобства отладки)
    if (context.Request.Path.StartsWithSegments("/swagger") ||
        context.Request.Method == "GET")
    {
        await next();
        return;
    }

    // Проверяем наличие заголовка Authorization
    if (!context.Request.Headers.ContainsKey("Authorization"))
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsJsonAsync(new { error = "Требуется авторизация" });
        return;
    }

    await next();
});

/// <summary>
/// Открыть дверь по команде (вызывается с дашборда) и дождаться прохода.
/// </summary>
/// <param name="req">DTO-запрос с ID пользователя.</param>
/// <param name="doorService">Сервис управления дверью (открытие + ожидание датчика).</param>
/// <returns>Результат выполнения запроса.</returns>
app.MapPost("/api/open", async (OpenDoorRequest req, DoorService doorService) =>
{
    try
    {
        // Запускаем процесс: открыть, подождать датчик, закрыть
        await doorService.OpenAndWaitAsync(req.UserId ?? Guid.Empty);
        return Results.Ok(new { status = "opened_and_closed" });
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

/// <summary>
/// Получить текущий статус двери (для отображения на сайте).
/// </summary>
/// <param name="repo">Репозиторий состояния.</param>
/// <returns>Объект с полями IsOpen и IsBroken.</returns>
app.MapGet("/api/state", async (IDeviceStateRepository repo) =>
{
    var state = await repo.GetAsync();

    // Возвращаем только то, что нужно фронтенду
    return Results.Ok(new
    {
        IsOpen = state.IsActive,
        IsBroken = state.IsBroken
    });
});

app.Run();