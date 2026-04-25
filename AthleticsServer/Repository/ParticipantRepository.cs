using AthleticsModel.Domain;
using Microsoft.Data.Sqlite; 
using log4net;
namespace AthleticsServer.Repository;

public class ParticipantRepository : IParticipantRepository
{
    private static readonly ILog log = LogManager.GetLogger(typeof(ParticipantRepository));
    private readonly string _connectionString;

    public ParticipantRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IEnumerable<Participant> FindByEventAndAgeGroup(int eventId, int minAge, int maxAge)
    {
        log.Info($"Finding participants by event: {eventId} and age group: {minAge}-{maxAge}");
        var participants = new List<Participant>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT p.* FROM participants p 
            INNER JOIN registrations r ON p.id = r.participant_id 
            WHERE r.event_id = @eventId AND p.age >= @minAge AND p.age <= @maxAge";
        command.Parameters.AddWithValue("@eventId", eventId);
        command.Parameters.AddWithValue("@minAge", minAge);
        command.Parameters.AddWithValue("@maxAge", maxAge);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            participants.Add(ExtractParticipant(reader));
        }
        return participants;
    }

    private Participant ExtractParticipant(SqliteDataReader reader)
    {
        return new Participant(
            reader["national_id"].ToString(),
            reader["name"].ToString(),
            Convert.ToInt32((object?)reader["age"])
        )
        {
            Id = Convert.ToInt32((object?)reader["id"])
        };
    }

    public void Add(Participant entity)
    {
        log.Info($"Adding participant: {entity.Name}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO participants (national_id, name, age) VALUES (@nid, @name, @age)";
        command.Parameters.AddWithValue("@nid", entity.NationalID);
        command.Parameters.AddWithValue("@name", entity.Name);
        command.Parameters.AddWithValue("@age", entity.Age);
        command.ExecuteNonQuery();
    }

    public void Update(Participant entity)
    {
        log.Info($"Updating participant: {entity.Id}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE participants SET national_id = @nid, name = @name, age = @age WHERE id = @id";
        command.Parameters.AddWithValue("@nid", entity.NationalID);
        command.Parameters.AddWithValue("@name", entity.Name);
        command.Parameters.AddWithValue("@age", entity.Age);
        command.Parameters.AddWithValue("@id", entity.Id);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        log.Info($"Deleting participant: {id}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM participants WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public Participant FindById(int id)
    {
        log.Info($"Finding participant by id: {id}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM participants WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return ExtractParticipant(reader);
        }
        return null;
    }

    public IEnumerable<Participant> FindAll()
    {
        log.Info("Finding all participants");
        var participants = new List<Participant>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM participants";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            participants.Add(ExtractParticipant(reader));
        }
        return participants;
    }
    public Participant FindByCnp(string cnp)
    {
        log.Info($"Finding participant by CNP: {cnp}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
    
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM participants WHERE national_id = @cnp";
        command.Parameters.AddWithValue("@cnp", cnp);
    
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return ExtractParticipant(reader);
        }
        return null;
    }
}