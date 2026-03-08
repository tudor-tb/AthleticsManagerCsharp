namespace TrackEventManagerCS.Domain;

using System;
using System.Collections.Generic;

public class Participant: Entity<int>
{
    private string NationalID { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public List<Registration> Registrations { get; set; }
    public Participant(string nationalID, string name, int age)
    {
        NationalID = nationalID;
        Name = name;
        Age = age;
        Registrations = new List<Registration>();
    }
    public void AddRegistration(Registration registration)
    {
        if(Registrations.Count==2){
            throw new Exception("Participant cannot register for more than 2 events.");
        }
        Registrations.Add(registration);
    }
    
}