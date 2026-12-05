using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Actuator.Core.Models;

namespace Actuator.Core.Control;

/// <summary>
/// Локальные правила проверки состояния двери (железо).
/// </summary>
public class AccessRule
{
    /// <summary>
    /// Проверяет, можно ли физически открыть дверь.
    /// </summary>
    public bool CanOpen(DeviceState state)
    {
        // Если дверь уже открыта или сломана - открывать нечего
        if (state.IsActive || state.IsBroken) return false;
        return true;
    }
}
