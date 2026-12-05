using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Actuator.Core.Enums;

namespace Actuator.Core.Models;

/// <summary>
/// Текущее состояние исполнительного устройства (двери).
/// </summary>
public class DeviceState
{
    /// <summary>Уникальный идентификатор устройства.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Понятное имя устройства.</summary>
    public string Name { get; set; } = "MainDoor";

    /// <summary>Тип исполнительного устройства.</summary>
    public DeviceType Type { get; set; } = DeviceType.Door;

    /// <summary>Флаг текущего состояния (открыто/включено).</summary>
    public bool IsActive { get; set; }

    /// <summary>Флаг исправности двери (исправна/неисправна) </summary>
    public bool IsBroken { get; set; }

    /// <summary>Идентификатор пользователя, который последним изменил состояние.</summary>
    public Guid? LastChangedBy { get; set; }

    /// <summary>Время последнего изменения состояния.</summary>
    public DateTime LastActionTime { get; set; } = DateTime.UtcNow;
}