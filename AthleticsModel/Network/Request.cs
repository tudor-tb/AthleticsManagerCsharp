using AthleticsModel.Domain;
namespace AthleticsModel.Network;

public class Request
{
    public RequestType Type { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public User User { get; set; }
    public int MinAge { get; set; }
    public int MaxAge { get; set; }
    public int EventId { get; set; }
    public int ParticipantId { get; set; }
    public string Cnp { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public List<TrackEvent> SelectedEvents { get; set; }
    public TrackEvent TrackEvent { get; set; }
    public string EventName { get; set; }
}