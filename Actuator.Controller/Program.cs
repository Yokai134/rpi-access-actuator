using Actuator.Controller.DTO;
using Actuator.Core.Services;
using Actuator.Core.Abstractions;
using Actuator.Core.Control;
using Actuator.Infrastructure.Actuators;
using Actuator.Infrastructure.Persistence;
using Actuator.Infrastructure.Sensors;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// РЕГИСТРАЦИЯ ЗАВИСИМОСТЕЙ
// ============================================================================

/// <summary>
/// Строка подключения к локальной SQLite-базе данных Actuator.
/// </summary>
/// <remarks>
/// Используется для хранения состояния двери (открыта/закрыта/сломана).
/// Это нужно, чтобы не терять состояние при перезагрузке приложения.
/// </remarks>
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=actuator.db";

/// <summary>
/// Флаг использования реального GPIO (для Raspberry Pi) или эмулятора (для разработки на ПК).
/// </summary>
/// <remarks>
/// <para>
/// Если <c>true</c> — используется <see cref="GpioRelayController"/> (реальное управление реле через GPIO).
/// Если <c>false</c> — используется <see cref="RelayController"/> (эмулятор, только логирует действия).
/// </para>
/// <para>
/// Настраивается в <c>appsettings.json</c>:
/// <code>
/// {
///   "ActuatorSettings": {
///     "UseRealGpio": false
///   }
/// }
/// </code>
/// </para>
/// </remarks>
var useRealGpio = builder.Configuration.GetValue<bool>("ActuatorSettings:UseRealGpio");

/// <summary>
/// Репозиторий для сохранения состояния двери в SQLite.
/// </summary>
/// <remarks>
/// Используется для того, чтобы после перезагрузки приложения
/// знать, в каком состоянии была дверь (открыта/закрыта).
/// </remarks>
builder.Services.AddSingleton<IDeviceStateRepository>(sp => new SqliteDeviceStateRepository(connectionString));

/// <summary>
/// Машина состояний для безопасного управления дверью.
/// </summary>
/// <remarks>
/// Проверяет, что дверь не сломана и не уже открыта, прежде чем открыть.
/// Выбрасывает <see cref="InvalidOperationException"/> при нарушении правил.
/// </remarks>
builder.Services.AddSingleton<DoorStateMachine>();

// ============================================================================
// СЕРВИСЫ УПРАВЛЕНИЯ ДВЕРЬЮ
// ============================================================================

/// <summary>
/// Датчик двери (определяет, прошёл ли человек через дверь).
/// </summary>
/// <remarks>
/// В текущей реализации используется <see cref="SimulatedDoorSensor"/> (эмулятор).
/// В продакшене нужно заменить на реальный датчик (например, инфракрасный или магнитный).
/// </remarks>
builder.Services.AddSingleton<IDoorSensor, SimulatedDoorSensor>();

/// <summary>
/// Сервис управления дверью (открытие, ожидание прохода, закрытие).
/// </summary>
/// <remarks>
/// <para>
/// Основной сценарий работы:
/// </para>
/// <list type="number">
/// <item>Получить текущее состояние двери из БД</item>
/// <item>Проверить через <see cref="DoorStateMachine"/>, что дверь можно открыть</item>
/// <item>Открыть дверь через <see cref="IActuator"/></item>
/// <item>Сохранить состояние "открыта" в БД</item>
/// <item>Ждать сигнала от <see cref="IDoorSensor"/> (человек прошёл)</item>
/// <item>Закрыть дверь через <see cref="IActuator"/></item>
/// <item>Сохранить состояние "закрыта" в БД</item>
/// </list>
/// </remarks>
builder.Services.AddSingleton<DoorService>();

// ============================================================================
// SWAGGER И CORS
// ============================================================================

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/// <summary>
/// CORS-политика: разрешаем все источники (для разработки).
/// </summary>
/// <remarks>
/// В продакшене нужно ограничить конкретными доменами (Sensors, Dashboard).
/// </remarks>
builder.Services.AddCors(options => options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

// ============================================================================
// РЕГИСТРАЦИЯ ACTUATOR (РЕЛЕ)
// ============================================================================

if (useRealGpio)
{
    /// <summary>
    /// Реальный GPIO-контроллер для Raspberry Pi.
    /// </summary>
    /// <remarks>
    /// Управляет физическим пином GPIO (по умолчанию пин 17).
    /// Подаёт HIGH для открытия двери, LOW для закрытия.
    /// </remarks>
    builder.Services.AddSingleton<IActuator, GpioRelayController>();
}
else
{
    /// <summary>
    /// Эмулятор реле для разработки на ПК.
    /// </summary>
    /// <remarks>
    /// Только логирует действия, не управляет реальным оборудованием.
    /// </remarks>
    builder.Services.AddSingleton<IActuator, RelayController>();
}

var app = builder.Build();

// ============================================================================
// MIDDLEWARE
// ============================================================================

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

/// <summary>
/// Middleware для проверки наличия токена авторизации.
/// </summary>
/// <remarks>
/// <para>
/// Проверяет только наличие заголовка <c>Authorization</c>.
/// Валидация токена происходит в Sensors (Actuator доверяет Sensors).
/// </para>
/// <para>
/// Пропускает:
/// <list type="bullet">
/// <item>Запросы к Swagger (для удобства отладки)</item>
/// <item>Все GET-запросы (для просмотра состояния двери)</item>
/// </list>
/// </para>
/// </remarks>
app.Use(async (context, next) =>
{
    // Пропускаем Swagger и GET-запросы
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

// ============================================================================
// ENDPOINTS
// ============================================================================

/// <summary>
/// Открыть дверь по команде и дождаться прохода.
/// </summary>
/// <remarks>
/// <para>
/// Это основной эндпоинт Actuator. Вызывается из Sensors после всех проверок прав.
/// </para>
/// <para>
/// Сценарий работы:
/// </para>
/// <list type="number">
/// <item>Получить текущее состояние двери из БД</item>
/// <item>Проверить через <see cref="DoorStateMachine"/>, что дверь можно открыть</item>
/// <item>Открыть дверь через <see cref="IActuator"/> (реле)</item>
/// <item>Сохранить состояние "открыта" в БД</item>
/// <item>Ждать сигнала от <see cref="IDoorSensor"/> (человек прошёл)</item>
/// <item>Закрыть дверь через <see cref="IActuator"/></item>
/// <item>Сохранить состояние "закрыта" в БД</item>
/// <item>Вернуть 200 OK</item>
/// </list>
/// <para>
/// Если дверь уже открыта или сломана — вернёт 400 Bad Request.
/// </para>
/// <para>
/// Пример запроса:
/// <code>
/// POST /api/open
/// Authorization: Bearer {token}
/// {
///   "userId": "12345678-1234-1234-1234-123456789012",
///   "deviceId": "11111111-1111-1111-1111-111111111111"
/// }
/// </code>
/// </para>
/// <para>
/// Пример ответа (200 OK):
/// <code>
/// {
///   "status": "opened_and_closed"
/// }
/// </code>
/// </para>
/// </remarks>
/// <param name="req">DTO-запрос с ID пользователя и ID двери.</param>
/// <param name="doorService">Сервис управления дверью.</param>
/// <returns>
/// 200 OK, если дверь успешно открыта и закрыта.
/// 400 Bad Request, если дверь уже открыта или сломана.
/// </returns>
app.MapPost("/api/open", async (OpenDoorRequest req, DoorService doorService) =>
{
    try
    {
        // Открываем дверь, ждём прохода, закрываем
        // DeviceId пока игнорируется (работаем с одной дверью), но передаётся для будущей поддержки нескольких дверей
        await doorService.OpenAndWaitAsync(req.UserId ?? Guid.Empty);
        return Results.Ok(new { status = "opened_and_closed" });
    }
    catch (InvalidOperationException ex)
    {
        // Дверь уже открыта или сломана
        return Results.BadRequest(new { error = ex.Message });
    }
}).WithTags("Access");

/// <summary>
/// Получить текущий статус двери (для отображения на сайте).
/// </summary>
/// <remarks>
/// <para>
/// Возвращает состояние двери из БД (открыта/закрыта, сломана/исправна).
/// Используется дашбордом для отображения статуса двери в реальном времени.
/// </para>
/// <para>
/// Пример запроса:
/// <code>
/// GET /api/state
/// </code>
/// </para>
/// <para>
/// Пример ответа (200 OK):
/// <code>
/// {
///   "isOpen": false,
///   "isBroken": false
/// }
/// </code>
/// </para>
/// </remarks>
/// <param name="repo">Репозиторий состояния двери.</param>
/// <returns>Объект с полями <c>IsOpen</c> и <c>IsBroken</c>.</returns>
app.MapGet("/api/state", async (IDeviceStateRepository repo) =>
{
    var state = await repo.GetAsync();
    return Results.Ok(new
    {
        IsOpen = state.IsActive,
        IsBroken = state.IsBroken
    });
}).WithTags("State");

app.Run();