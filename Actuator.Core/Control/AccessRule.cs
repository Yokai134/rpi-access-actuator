using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actuator.Core.Control;

/// <summary>
/// Класс, содержащий бизнес-логику проверки правил доступа.
/// </summary>
public class AccessRule
{
    /// <summary>
    /// Проверяет, можно ли открыть устройство для указанного пользователя.
    /// (Временная заглушка, логика будет добавлена позже).
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <returns>True, если доступ разрешен.</returns>
    public bool CanOpen(Guid userId) => true;
}