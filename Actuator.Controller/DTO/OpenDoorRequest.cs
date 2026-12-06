using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actuator.Controller.DTO;

/// <summary>
/// DTO-запрос на открытие двери.
/// </summary>
public class OpenDoorRequest
{
    /// <summary>ID пользователя, инициировавшего открытие.</summary>
    public Guid? UserId { get; set; }
}