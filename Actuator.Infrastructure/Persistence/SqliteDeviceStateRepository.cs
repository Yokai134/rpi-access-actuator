using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dapper;
using Microsoft.Data.Sqlite;
using Actuator.Core.Abstractions;
using Actuator.Core.Enums;
using Actuator.Core.Models;

namespace Actuator.Infrastructure.Persistence;

/// <summary>
/// Хранилище состояния двери в локальной БД (чтобы не терять состояние при перезагрузке).
/// </summary>
public class SqliteDeviceStateRepository : IDeviceStateRepository
{
    private readonly string _connectionString;

    /// <summary>
    /// Инициализирует репозиторий состояния устройства.
    /// </summary>
    /// <param name="connectionString">Строка подключения к SQLite.</param>
    public SqliteDeviceStateRepository(string connectionString) => _connectionString = connectionString;

    /// <summary>
    /// Получает состояние двери из БД. Если БД пуста - создает дефолтную дверь.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Объект состояния двери.</returns>
    public async Task<DeviceState> GetAsync(CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);

        // Создаем таблицу при первом обращении, если её нет
        await connection.ExecuteAsync(@"CREATE TABLE IF NOT EXISTS DeviceState (
            Id TEXT PRIMARY KEY, Name TEXT, Type INTEGER, IsActive INTEGER, IsBroken INTEGER, 
            LastChangedBy TEXT, LastActionTime TEXT);");

        // Получаем сырые данные из базы
        var rawState = await connection.QueryFirstOrDefaultAsync("SELECT * FROM DeviceState LIMIT 1");

        // Если база пуста, создаем дефолтное состояние
        if (rawState == null)
        {
            var defaultState = new DeviceState { Name = "MainDoor", IsActive = false };
            await SaveAsync(defaultState, ct);
            return defaultState;
        }

        // Вручную собираем объект, чтобы избежать ошибок Dapper при конвертации Guid
        return new DeviceState
        {
            Id = Guid.Parse((string)rawState.Id),
            Name = (string)rawState.Name,
            Type = (DeviceType)Convert.ToInt32(rawState.Type),
            IsActive = Convert.ToInt32(rawState.IsActive) == 1,
            IsBroken = Convert.ToInt32(rawState.IsBroken) == 1,
            LastChangedBy = string.IsNullOrEmpty((string)rawState.LastChangedBy)
                ? null
                : Guid.Parse((string)rawState.LastChangedBy),
            LastActionTime = DateTime.Parse((string)rawState.LastActionTime)
        };
    }

    /// <summary>
    /// Сохраняет состояние (открыто/закрыто) в БД.
    /// </summary>
    /// <param name="state">Объект состояния двери.</param>
    /// <param name="ct">Токен отмены операции.</param>
    public async Task SaveAsync(DeviceState state, CancellationToken ct = default)
    {
        using var connection = new SqliteConnection(_connectionString);

        // Используем UPSERT (вставить или обновить), чтобы не плодить дубликаты
        await connection.ExecuteAsync(@"
            INSERT INTO DeviceState (Id, Name, Type, IsActive, IsBroken, LastChangedBy, LastActionTime)
            VALUES (@Id, @Name, @Type, @IsActive, @IsBroken, @LastChangedBy, @LastActionTime)
            ON CONFLICT(Id) DO UPDATE SET 
                IsActive = excluded.IsActive, 
                LastChangedBy = excluded.LastChangedBy,
                LastActionTime = excluded.LastActionTime;",
            new
            {
                Id = state.Id.ToString(), // Важно: Guid сохраняем как строку
                state.Name,
                Type = (int)state.Type,
                IsActive = state.IsActive ? 1 : 0,
                IsBroken = state.IsBroken ? 1 : 0,
                LastChangedBy = state.LastChangedBy?.ToString(),
                LastActionTime = state.LastActionTime.ToString("O")
            });
    }
}