using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Actuator.Core.Abstractions;
using Actuator.Core.Control;

namespace Actuator.Core.Services;

/// <summary>
/// Сервис для управления дверью (открытие, закрытие, ожидание прохода).
/// </summary>
public class DoorService
{
    private readonly IActuator _actuator;
    private readonly IDoorSensor _doorSensor;
    private readonly IDeviceStateRepository _repo;
    private readonly DoorStateMachine _sm;
    private readonly ILogger<DoorService> _logger;

    public DoorService(IActuator actuator, IDoorSensor doorSensor, IDeviceStateRepository repo, DoorStateMachine sm, ILogger<DoorService> logger)
    {
        _actuator = actuator;
        _doorSensor = doorSensor;
        _repo = repo;
        _sm = sm;
        _logger = logger;
    }

    /// <summary>
    /// Открывает дверь, ждет прохода и закрывает.
    /// </summary>
    public async Task OpenAndWaitAsync(Guid userId, CancellationToken ct = default)
    {
        var state = await _repo.GetAsync(ct);
        if (state.IsActive) throw new InvalidOperationException("Дверь уже открыта");

        // Открываем
        var newState = _sm.Open(state, userId);
        await _actuator.OpenAsync(ct);
        await _repo.SaveAsync(newState, ct);
        _logger.LogInformation("Дверь открыта для пользователя {UserId}", userId);

        // Ждем прохода
        await _doorSensor.WaitForPassageAsync(ct);

        // Закрываем
        await _actuator.CloseAsync(ct);
        newState.IsActive = false;
        newState.LastActionTime = DateTime.UtcNow;
        await _repo.SaveAsync(newState, ct);
        _logger.LogInformation("Дверь закрыта после прохода");
    }
}
