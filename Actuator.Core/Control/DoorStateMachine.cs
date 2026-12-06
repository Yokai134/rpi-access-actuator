using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Actuator.Core.Models;

namespace Actuator.Core.Control;

/// <summary>
/// Машина состояний для безопасного управления дверью.
/// </summary>
public class DoorStateMachine
{
    /// <summary>
    /// Переход в состояние "Открыто". 
    /// Выбрасывает исключение, если дверь сломана или уже открыта.
    /// </summary>
    /// <param name="state">Текущее состояние двери.</param>
    /// <param name="userId">Идентификатор пользователя, который открывает дверь.</param>
    /// <returns>Новый объект состояния двери (открыта).</returns>
    /// <exception cref="InvalidOperationException">Выбрасывается, если дверь сломана или уже открыта.</exception>
    public DeviceState Open(DeviceState state, Guid userId)
    {
        if (state.IsBroken) throw new InvalidOperationException("Дверь сломана");
        if (state.IsActive) throw new InvalidOperationException("Дверь уже открыта");

        return new DeviceState
        {
            Id = state.Id,
            Name = state.Name,
            Type = state.Type,
            IsActive = true,
            LastChangedBy = userId,
            LastActionTime = DateTime.UtcNow
        };
    }
}