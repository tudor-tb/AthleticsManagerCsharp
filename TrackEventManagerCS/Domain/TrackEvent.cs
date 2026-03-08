namespace TrackEventManagerCS.Domain;

public class TrackEvent: Entity<int>
{
    public string Name { get; set; }
    public int Distance { get; set; }
    public List<AgeGroup> AgeGroups { get; set; }
    public List<Registration> Registrations { get; set; }
    
    public TrackEvent(string name, int distance, List<AgeGroup> ageGroups)
    {
        Name = name;
        Distance = distance;
        AgeGroups = ageGroups;
        Registrations = new List<Registration>();
    }
    public void addRegistration(Registration registration)
    {
        Registrations.Add(registration);
    }
}