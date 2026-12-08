using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Actuator.Core.Abstractions;
using Microsoft.Extensions.Logging;

namespace Actuator.Infrastructure.Sensors;

/// <summary>
/// Эмулятор датчика двери.
/// </summary>
public class SimulatedDoorSensor : IDoorSensor
{
    private readonly ILogger<SimulatedDoorSensor> _logger;
    private readonly Random _random = new();

    public SimulatedDoorSensor(ILogger<SimulatedDoorSensor> logger) => _logger = logger;

    /// <summary>
    /// Имитирует ожидание прохода человека.
    /// </summary>
    public async Task<bool> WaitForPassageAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Датчик: ожидание прохода...");

        // Имитация: человек проходит за 1-3 секунды
        await Task.Delay(_random.Next(1000, 3000), ct);

        _logger.LogInformation("Датчик: проход зафиксирован.");
        return true;
    }
}
