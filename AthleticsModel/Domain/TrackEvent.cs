using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace AthleticsModel.Domain;

[Table("track_events")]
public class TrackEvent : Entity<int>
{
    [Column("name")]
    public string Name { get; set; }
    
    [Column("distance")]
    public int Distance { get; set; }
    
    [Column("min_age")]
    public int MinAge { get; set; }
    
    [Column("max_age")]
    public int MaxAge { get; set; }
    
    [JsonIgnore]
    public List<Registration> Registrations { get; set; }

    public TrackEvent(string name, int distance, int minAge, int maxAge)
    {
        Name = name;
        Distance = distance;
        Registrations = new List<Registration>();
        MinAge = minAge;
        MaxAge = maxAge;
    }
    
    protected TrackEvent() { }

    public void addRegistration(Registration registration)
    {
        Registrations.Add(registration);
    }
}