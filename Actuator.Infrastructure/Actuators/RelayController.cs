using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Actuator.Core.Abstractions;
using Microsoft.Extensions.Logging;

namespace Actuator.Infrastructure.Actuators;

/// <summary>
/// Эмулятор реле для тестирования логики без физического оборудования.
/// </summary>
public class RelayController : IActuator
{
    private readonly ILogger<RelayController> _logger;

    public RelayController(ILogger<RelayController> logger)
    {
        _logger = logger;
    }

    /// <summary>Имитирует разблокировку двери.</summary>
    public Task OpenAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Эмулятор реле: Дверь ОТКРЫТА (разблокирована)");
        return Task.CompletedTask;
    }

    /// <summary>Имитирует блокировку двери.</summary>
    public Task CloseAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Эмулятор реле: Дверь ЗАКРЫТА (заблокирована)");
        return Task.CompletedTask;
    }
}
