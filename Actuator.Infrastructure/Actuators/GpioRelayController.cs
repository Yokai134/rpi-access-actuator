using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Device.Gpio;
using Actuator.Core.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;

namespace Actuator.Infrastructure.Actuators;

/// <summary>
/// Контроллер реле для Raspberry Pi. Управляет физическим пином GPIO.
/// </summary>
public class GpioRelayController : IActuator, IDisposable
{
    private readonly ILogger<GpioRelayController> _logger;
    private readonly GpioController _gpio;
    private readonly int _pin;

    /// <summary>
    /// Инициализирует контроллер для указанного пина.
    /// </summary>
    /// <param name="logger">Логгер.</param>
    /// <param name="pin">Номер GPIO-пина (по умолчанию 17).</param>
    public GpioRelayController(ILogger<GpioRelayController> logger, int pin = 17)
    {
        _logger = logger;
        _pin = pin;

        _gpio = new GpioController();
        _gpio.OpenPin(_pin, PinMode.Output);
        _logger.LogInformation("GPIO пин {Pin} инициализирован как Output", _pin);
    }

    /// <summary>
    /// Подает высокий сигнал (HIGH) на пин, разблокируя дверь.
    /// </summary>
    public Task OpenAsync(CancellationToken ct = default)
    {
        _gpio.Write(_pin, PinValue.High);
        _logger.LogInformation("GPIO: Подал HIGH на пин {Pin}. Дверь ОТКРЫТА", _pin);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Подает низкий сигнал (LOW) на пин, блокируя дверь.
    /// </summary>
    public Task CloseAsync(CancellationToken ct = default)
    {
        _gpio.Write(_pin, PinValue.Low);
        _logger.LogInformation("GPIO: Подал LOW на пин {Pin}. Дверь ЗАКРЫТА", _pin);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Освобождает ресурсы GPIO.
    /// </summary>
    public void Dispose()
    {
        _gpio?.Dispose();
    }
}