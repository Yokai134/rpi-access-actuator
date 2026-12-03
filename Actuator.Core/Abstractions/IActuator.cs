using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actuator.Core.Abstractions;

/// <summary>
/// Интерфейс для управления исполнительными устройствами (дверью).
/// </summary>
public interface IActuator
{
    /// <summary>
    /// Открыть дверь (разблокировать).
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    Task OpenAsync(CancellationToken ct = default);

    /// <summary>
    /// Закрыть дверь (заблокировать).
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    Task CloseAsync(CancellationToken ct = default);
}
