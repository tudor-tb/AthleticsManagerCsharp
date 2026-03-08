namespace TrackEventManagerCS.Domain;
using System;
public class Registration : Entity<int>
{
    public Participant Participant { get; set; }
    public TrackEvent TrackEvent { get; set; }
    public DateTime RegistrationDate { get; set; }
    
    public Registration(Participant participant, TrackEvent trackEvent, DateTime registrationDate)
    {
        Participant = participant;
        TrackEvent = trackEvent;
        RegistrationDate = registrationDate;
    }
    
}