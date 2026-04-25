using AthleticsModel.Domain;

namespace AthleticsModel.Network;

public class Response
{
    public ResponseType Type { get; set; }
    public string ErrorMessage { get; set; }
    public User User { get; set; }
    public TrackEvent[] Events { get; set; }
    public Participant[] Participants { get; set; }
    public int Count { get; set; }
    public Participant Participant { get; set; }
    public TrackEvent TrackEvent { get; set; }
}