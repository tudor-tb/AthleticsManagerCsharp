using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace AthleticsModel.Domain;

[Table("participants")]
public class Participant : Entity<int>
{
    [Column("national_id")]
    public string NationalID { get; set; }
    
    [Column("name")]
    public string Name { get; set; }
    
    [Column("age")]
    public int Age { get; set; }
    [JsonIgnore]
    public List<Registration> Registrations { get; set; }

    public Participant(string nationalID, string name, int age)
    {
        NationalID = nationalID;
        Name = name;
        Age = age;
        Registrations = new List<Registration>();
    }
    
    protected Participant() { } 

    public void AddRegistration(Registration registration)
    {
        if(Registrations.Count == 2){
            throw new Exception("Participant cannot register for more than 2 events.");
        }
        Registrations.Add(registration);
    }
}