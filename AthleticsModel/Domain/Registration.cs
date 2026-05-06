using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace AthleticsModel.Domain;

[Table("registrations")] 
public class Registration : Entity<int>
{
    [Column("participant_id")] 
    public int ParticipantId { get; set; }
    [JsonIgnore]
    [ForeignKey("ParticipantId")]
    public Participant Participant { get; set; }
    
    [Column("event_id")] 
    public int TrackEventId { get; set; }
    [ForeignKey("TrackEventId")]
    public TrackEvent TrackEvent { get; set; }
    
    [Column("registration_date")]
    public DateTime RegistrationDate { get; set; }

    public Registration(Participant participant, TrackEvent trackEvent, DateTime registrationDate)
    {
        Participant = participant;
        TrackEvent = trackEvent;
        RegistrationDate = registrationDate;
    }
    
    protected Registration() { }
}