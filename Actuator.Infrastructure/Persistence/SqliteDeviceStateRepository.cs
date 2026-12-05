using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dapper;
using Microsoft.Data.Sqlite;
using Actuator.Core.Abstractions;
using Actuator.Core.Models;

namespace Actuator.Infrastructure.Persistence;

/// <summary>
/// Хранилище состояния двери в локальной БД (чтобы не терять состояние при перезагрузке).
/// </summary>
public class SqliteDeviceStateRepository : IDeviceStateRepository
{
    private readonly string _connectionString;
    public SqliteDeviceStateRepository(string connectionString) => _connectionString = connectionString;

    /// <summary>
    /// Получает состояние двери из БД. Если БД пуста - создает дефолтную дверь.
    /// </summary>
    public async Task<DeviceState> GetAsync(CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);

        await connection.ExecuteAsync(@"CREATE TABLE IF NOT EXISTS DeviceState (
            Id TEXT PRIMARY KEY, Name TEXT, Type INTEGER, IsActive INTEGER, IsBroken INTEGER, 
            LastChangedBy TEXT, LastActionTime TEXT);");

        var state = await connection.QueryFirstOrDefaultAsync<DeviceState>("SELECT * FROM DeviceState LIMIT 1");

        if (state == null)
        {
            state = new DeviceState { Name = "MainDoor", IsActive = false };
            await SaveAsync(state, ct);
        }
        return state;
    }

    /// <summary>
    /// Сохраняет состояние (открыто/закрыто) в БД.
    /// </summary>
    public async Task SaveAsync(DeviceState state, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.ExecuteAsync(@"
            INSERT INTO DeviceState (Id, Name, Type, IsActive, IsBroken, LastChangedBy, LastActionTime)
            VALUES (@Id, @Name, @Type, @IsActive, @IsBroken, @LastChangedBy, @LastActionTime)
            ON CONFLICT(Id) DO UPDATE SET IsActive = excluded.IsActive, LastActionTime = excluded.LastActionTime;",
            new
            {
                state.Id,
                state.Name,
                Type = (int)state.Type,
                IsActive = state.IsActive ? 1 : 0,
                IsBroken = state.IsBroken ? 1 : 0,
                LastChangedBy = state.LastChangedBy?.ToString(),
                LastActionTime = state.LastActionTime.ToString("O")
            });
    }
}