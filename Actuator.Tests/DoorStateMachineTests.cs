using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Actuator.Core.Control;
using Actuator.Core.Models;
using Xunit;

namespace Actuator.Tests;

/// <summary>
/// Тесты для машины состояний двери (DoorStateMachine).
/// </summary>
public class DoorStateMachineTests
{
    private readonly DoorStateMachine _sm = new();

    /// <summary>
    /// Нельзя открыть уже открытую дверь.
    /// </summary>
    [Fact]
    public void Open_WhenAlreadyOpen_ThrowsException()
    {
        // Arrange
        var state = new DeviceState { IsActive = true };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _sm.Open(state, Guid.NewGuid()));
    }

    /// <summary>
    /// Нельзя открыть сломанную дверь.
    /// </summary>
    [Fact]
    public void Open_WhenBroken_ThrowsException()
    {
        // Arrange
        var state = new DeviceState { IsActive = false, IsBroken = true };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _sm.Open(state, Guid.NewGuid()));
    }

    /// <summary>
    /// Успешное открытие закрытой двери.
    /// </summary>
    [Fact]
    public void Open_WhenClosed_ReturnsOpenState()
    {
        // Arrange
        var state = new DeviceState { IsActive = false, IsBroken = false };
        var userId = Guid.NewGuid();

        // Act
        var result = _sm.Open(state, userId);

        // Assert
        Assert.True(result.IsActive);
        Assert.Equal(userId, result.LastChangedBy);
    }
}