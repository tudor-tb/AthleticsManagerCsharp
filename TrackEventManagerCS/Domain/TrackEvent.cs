namespace TrackEventManagerCS.Domain;

public class TrackEvent: Entity<int>
{
    public string Name { get; set; }
    public int Distance { get; set; }
    public List<Registration> Registrations { get; set; }
    public int MinAge { get; set; }
    public int MaxAge { get; set; }
    public TrackEvent(string name, int distance, int minAge, int maxAge)
    {
        Name = name;
        Distance = distance;
        Registrations = new List<Registration>();
        MinAge = minAge;
        MaxAge = maxAge;
    }
    public void addRegistration(Registration registration)
    {
        Registrations.Add(registration);
    }
}