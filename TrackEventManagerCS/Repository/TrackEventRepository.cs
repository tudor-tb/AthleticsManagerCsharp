namespace TrackEventManagerCS.Repository;

using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using log4net;
using TrackEventManagerCS.Domain;

public class TrackEventRepository : ITrackEventRepository
{
    private static readonly ILog log = LogManager.GetLogger(typeof(TrackEventRepository));
    private readonly string _connectionString;

    public TrackEventRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IEnumerable<TrackEvent> FindByAgeGroup(int minAge, int maxAge)
    {
        log.Info($"Finding events by age group: {minAge}-{maxAge}");
        var events = new List<TrackEvent>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM track_events WHERE min_age >= @minAge AND max_age <= @maxAge";
        command.Parameters.AddWithValue("@minAge", minAge);
        command.Parameters.AddWithValue("@maxAge", maxAge);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            events.Add(ExtractTrackEvent(reader));
        }
        return events;
    }

    private TrackEvent ExtractTrackEvent(SqliteDataReader reader)
    {
        return new TrackEvent(
            reader["name"].ToString(),
            Convert.ToInt32(reader["distance"]),
            Convert.ToInt32(reader["min_age"]),
            Convert.ToInt32(reader["max_age"])
        )
        {
            Id = Convert.ToInt32(reader["id"])
        };
    }

    public void Add(TrackEvent entity)
    {
        log.Info($"Adding track event: {entity.Name}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO track_events (name, distance, min_age, max_age) VALUES (@name, @dist, @min, @max)";
        command.Parameters.AddWithValue("@name", entity.Name);
        command.Parameters.AddWithValue("@dist", entity.Distance);
        command.Parameters.AddWithValue("@min", entity.MinAge);
        command.Parameters.AddWithValue("@max", entity.MaxAge);
        command.ExecuteNonQuery();
    }

    public void Update(TrackEvent entity)
    {
        log.Info($"Updating track event: {entity.Id}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE track_events SET name = @name, distance = @dist, min_age = @min, max_age = @max WHERE id = @id";
        command.Parameters.AddWithValue("@name", entity.Name);
        command.Parameters.AddWithValue("@dist", entity.Distance);
        command.Parameters.AddWithValue("@min", entity.MinAge);
        command.Parameters.AddWithValue("@max", entity.MaxAge);
        command.Parameters.AddWithValue("@id", entity.Id);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        log.Info($"Deleting track event: {id}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM track_events WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public TrackEvent FindById(int id)
    {
        log.Info($"Finding track event by id: {id}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM track_events WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return ExtractTrackEvent(reader);
        }
        return null;
    }

    public IEnumerable<TrackEvent> FindAll()
    {
        log.Info("Finding all track events");
        var events = new List<TrackEvent>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM track_events";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            events.Add(ExtractTrackEvent(reader));
        }
        return events;
    }
}