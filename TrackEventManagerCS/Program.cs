using System;
using System.Configuration;
using log4net;
using log4net.Config;
using TrackEventManagerCS.Domain;
using TrackEventManagerCS.Repository;

namespace TrackEventManagerCS
{
    class Program
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Program));

        static void Main(string[] args)
        {
            XmlConfigurator.Configure();

            string connectionString = ConfigurationManager.ConnectionStrings["TrackEventDB"]?.ConnectionString;

            if (string.IsNullOrEmpty(connectionString))
            {
                log.Error("Nu s-a gasit connection string-ul 'TrackEventDB' in App.config!");
                return;
            }

            var userRepo = new UserRepository(connectionString);
            var eventRepo = new TrackEventRepository(connectionString);
            var participantRepo = new ParticipantRepository(connectionString);
            var registrationRepo = new RegistrationRepository(connectionString);

            var newUser = new User("admin_cs", "parola_cs");
            userRepo.Add(newUser);
            foreach (var u in userRepo.FindAll())
            {
                Console.WriteLine($"Gasit user: {u.Username}");
            }

            var newEvent = new TrackEvent("100m Garduri", 100, 10, 14);
            eventRepo.Add(newEvent);
            foreach (var e in eventRepo.FindAll())
            {
                Console.WriteLine($"Gasita proba: {e.Name} (Distanta: {e.Distance}m)");
            }
        }
    }
}