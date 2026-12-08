using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actuator.Core.Abstractions;

/// <summary>
/// Интерфейс для датчика, который определяет, прошел ли человек через дверь.
/// </summary>
public interface IDoorSensor
{
    /// <summary>
    /// Ожидает сигнала о том, что человек прошел (или таймаут).
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>True, если человек прошел, False, если таймаут.</returns>
    Task<bool> WaitForPassageAsync(CancellationToken ct = default);
}
