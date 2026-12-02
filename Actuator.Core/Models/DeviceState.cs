using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Actuator.Core.Enums;

namespace Actuator.Core.Models;

/// <summary>
/// Текущее состояние исполнительного устройства.
/// </summary>
public class DeviceState
{
    /// <summary>Уникальный идентификатор устройства (первичный ключ).</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Понятное имя устройства (например, "Главная дверь", "Свет в лабе").</summary>
    public string Name { get; set; } = "MainDoor";

    /// <summary>Тип устройства (Дверь, Свет, Вентиляция).</summary>
    public DeviceType Type { get; set; } = DeviceType.Door;

    /// <summary>Флаг активности (открыта/включено).</summary>
    public bool IsActive { get; set; }

    /// <summary>Идентификатор пользователя, который последним изменил состояние.</summary>
    public Guid? LastChangedBy { get; set; }

    /// <summary>Время последнего изменения состояния.</summary>
    public DateTime LastActionTime { get; set; } = DateTime.UtcNow;
}
