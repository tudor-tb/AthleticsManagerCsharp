using AthleticsModel.Domain;
using Microsoft.Data.Sqlite; 
using log4net;
namespace AthleticsServer.Repository;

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
            Convert.ToInt32((object?)reader["distance"]),
            Convert.ToInt32((object?)reader["min_age"]),
            Convert.ToInt32((object?)reader["max_age"])
        )
        {
            Id = Convert.ToInt32((object?)reader["id"])
        };
    }

    public void Add(TrackEvent entity)
    {
        log.Info($"Adding track event: {entity.Name}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var insertCommand = connection.CreateCommand();
        insertCommand.CommandText = "INSERT INTO track_events (name, distance, min_age, max_age) VALUES (@name, @dist, @min, @max)";
        insertCommand.Parameters.AddWithValue("@name", entity.Name);
        insertCommand.Parameters.AddWithValue("@dist", entity.Distance);
        insertCommand.Parameters.AddWithValue("@min", entity.MinAge);
        insertCommand.Parameters.AddWithValue("@max", entity.MaxAge);
        insertCommand.ExecuteNonQuery();
        using var selectCommand = connection.CreateCommand();
        selectCommand.CommandText = "SELECT last_insert_rowid()";
        var generatedId = selectCommand.ExecuteScalar();

        if (generatedId != null)
        {
            entity.Id = Convert.ToInt32(generatedId);
            log.Info($"Track event added with newly generated ID: {entity.Id}");
        }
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
    public TrackEvent FindByNameAndAge(string name, int age)
    {
        log.Info($"Finding track event by name: {name} and age: {age}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM track_events WHERE name = @name AND min_age <= @age AND max_age >= @age";
        command.Parameters.AddWithValue("@name", name);
        command.Parameters.AddWithValue("@age", age);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return ExtractTrackEvent(reader);
        }
        return null;
    }
}