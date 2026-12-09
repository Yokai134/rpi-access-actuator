using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Actuator.Core.Abstractions;
using Actuator.Core.Control;
using Actuator.Core.Models;
using Actuator.Core.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Actuator.Tests;

/// <summary>
/// Тесты для сервиса управления дверью (DoorService).
/// </summary>
public class DoorServiceTests
{
    /// <summary>
    /// Проверяем, что при открытии двери вызывается метод OpenAsync у актуатора.
    /// </summary>
    [Fact]
    public async Task OpenAsync_CallsActuatorOpen()
    {
        // Arrange
        var mockActuator = new Mock<IActuator>();
        var mockSensor = new Mock<IDoorSensor>();
        var mockRepo = new Mock<IDeviceStateRepository>();
        var mockLogger = new Mock<ILogger<DoorService>>();
        var sm = new DoorStateMachine();

        // Настраиваем репозиторий: возвращаем закрытую дверь
        mockRepo.Setup(x => x.GetAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new DeviceState { IsActive = false });

        var service = new DoorService(mockActuator.Object, mockSensor.Object, mockRepo.Object, sm, mockLogger.Object);

        // Act
        await service.OpenAndWaitAsync(Guid.NewGuid());

        // Assert
        mockActuator.Verify(x => x.OpenAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}