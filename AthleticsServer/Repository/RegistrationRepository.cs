using AthleticsModel.Domain;
using Microsoft.Data.Sqlite; 
using log4net;
namespace AthleticsServer.Repository;

public class RegistrationRepository : IRegistrationRepository
{
    private static readonly ILog log = LogManager.GetLogger(typeof(RegistrationRepository));
    private readonly string _connectionString;

    public RegistrationRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int CountByEvent(int eventId)
    {
        log.Info($"Counting registrations for event: {eventId}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM registrations WHERE event_id = @eventId";
        command.Parameters.AddWithValue("@eventId", eventId);

        return Convert.ToInt32((object?)command.ExecuteScalar());
    }

    public IEnumerable<Registration> FindByParticipant(int participantId)
    {
        log.Info($"Finding registrations for participant: {participantId}");
        var registrations = new List<Registration>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT r.id, r.participant_id, r.event_id, r.registration_date, 
                   p.national_id, p.name as p_name, p.age, 
                   e.name as e_name, e.distance, e.min_age, e.max_age 
            FROM registrations r 
            INNER JOIN participants p ON r.participant_id = p.id 
            INNER JOIN track_events e ON r.event_id = e.id 
            WHERE r.participant_id = @participantId";
        command.Parameters.AddWithValue("@participantId", participantId);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            registrations.Add(ExtractRegistration(reader));
        }
        return registrations;
    }

    private Registration ExtractRegistration(SqliteDataReader reader)
    {
        var participant = new Participant(
            reader["national_id"].ToString(),
            reader["p_name"].ToString(),
            Convert.ToInt32((object?)reader["age"])
        ) { Id = Convert.ToInt32((object?)reader["participant_id"]) };

        var trackEvent = new TrackEvent(
            reader["e_name"].ToString(),
            Convert.ToInt32((object?)reader["distance"]),
            Convert.ToInt32((object?)reader["min_age"]),
            Convert.ToInt32((object?)reader["max_age"])
        ) { Id = Convert.ToInt32((object?)reader["event_id"]) };

        return new Registration(
            participant,
            trackEvent,
            DateTime.Parse((string)reader["registration_date"].ToString())
        ) { Id = Convert.ToInt32((object?)reader["id"]) };
    }

    public void Add(Registration entity)
    {
        log.Info("Adding registration");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO registrations (participant_id, event_id, registration_date) VALUES (@pId, @eId, @date)";
        command.Parameters.AddWithValue("@pId", entity.Participant.Id);
        command.Parameters.AddWithValue("@eId", entity.TrackEvent.Id);
        command.Parameters.AddWithValue("@date", entity.RegistrationDate.ToString("yyyy-MM-dd"));
        command.ExecuteNonQuery();
    }

    public void Update(Registration entity)
    {
        log.Info($"Updating registration: {entity.Id}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE registrations SET participant_id = @pId, event_id = @eId, registration_date = @date WHERE id = @id";
        command.Parameters.AddWithValue("@pId", entity.Participant.Id);
        command.Parameters.AddWithValue("@eId", entity.TrackEvent.Id);
        command.Parameters.AddWithValue("@date", entity.RegistrationDate.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@id", entity.Id);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        log.Info($"Deleting registration: {id}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM registrations WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public Registration FindById(int id)
    {
        log.Info($"Finding registration by id: {id}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT r.id, r.participant_id, r.event_id, r.registration_date, 
                   p.national_id, p.name as p_name, p.age, 
                   e.name as e_name, e.distance, e.min_age, e.max_age 
            FROM registrations r 
            INNER JOIN participants p ON r.participant_id = p.id 
            INNER JOIN track_events e ON r.event_id = e.id 
            WHERE r.id = @id";
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return ExtractRegistration(reader);
        }
        return null;
    }

    public IEnumerable<Registration> FindAll()
    {
        log.Info("Finding all registrations");
        var registrations = new List<Registration>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT r.id, r.participant_id, r.event_id, r.registration_date, 
                   p.national_id, p.name as p_name, p.age, 
                   e.name as e_name, e.distance, e.min_age, e.max_age 
            FROM registrations r 
            INNER JOIN participants p ON r.participant_id = p.id 
            INNER JOIN track_events e ON r.event_id = e.id";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            registrations.Add(ExtractRegistration(reader));
        }
        return registrations;
    }
    public Registration FindByParticipantAndEvent(int participantId, int eventId)
    {
        log.Info($"Finding registration for participant {participantId} and event {eventId}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
        SELECT r.id, r.participant_id, r.event_id, r.registration_date, 
               p.national_id, p.name as p_name, p.age, 
               e.name as e_name, e.distance, e.min_age, e.max_age 
        FROM registrations r 
        INNER JOIN participants p ON r.participant_id = p.id 
        INNER JOIN track_events e ON r.event_id = e.id 
        WHERE r.participant_id = @pId AND r.event_id = @eId";
        command.Parameters.AddWithValue("@pId", participantId);
        command.Parameters.AddWithValue("@eId", eventId);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return ExtractRegistration(reader);
        }
        return null;
    }
}