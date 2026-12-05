using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Actuator.Core.Models;

namespace Actuator.Core.Abstractions;

/// <summary>
/// Интерфейс для сохранения и чтения состояния устройства.
/// </summary>
public interface IDeviceStateRepository
{
    Task<DeviceState> GetAsync(CancellationToken ct = default);
    Task SaveAsync(DeviceState state, CancellationToken ct = default);
}