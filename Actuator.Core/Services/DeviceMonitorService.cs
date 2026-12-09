using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;
using Actuator.Core.Abstractions;
using Actuator.Core.Control;
using Microsoft.Extensions.Hosting;
namespace Actuator.Core.Services;

/// <summary>
/// Фоновая служба, которая периодически проверяет и логирует состояние двери.
/// </summary>
public class DeviceMonitorService : BackgroundService
{
    private readonly IDeviceStateRepository _repo;
    private readonly ILogger<DeviceMonitorService> _logger;

    public DeviceMonitorService(IDeviceStateRepository repo, ILogger<DeviceMonitorService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    /// <summary>
    /// Основной цикл работы службы. Выполняется до остановки приложения.
    /// </summary>
    /// <param name="stoppingToken">Токен отмены для корректной остановки.</param>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var state = await _repo.GetAsync(stoppingToken);
            _logger.LogInformation("Мониторинг: Дверь '{Name}'. Открыта: {IsActive}", state.Name, state.IsActive);
            await Task.Delay(5000, stoppingToken);
        }
    }
}