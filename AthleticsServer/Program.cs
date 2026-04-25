using System;
using System.Configuration;
using AthleticsModel.Service;
using AthleticsServer.Repository;
using AthleticsServer.Server;
using AthleticsServer.Service;
using log4net;
using log4net.Config;
namespace AthleticsServer
{
    internal static class Program
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Program));
    
        [STAThread]
        static void Main()
        {
            XmlConfigurator.Configure();
            log.Info("Pornire server...");

            string connectionString = ConfigurationManager.ConnectionStrings["TrackEventDB"]?.ConnectionString;

            if (string.IsNullOrEmpty(connectionString))
            {
                log.Error("Nu s-a gasit connection string-ul 'TrackEventDB' in App.config!");
                Console.WriteLine("EROARE: Baza de date nu este configurata. Serverul se va inchide.");
                Console.ReadLine();
                return; 
            }

            log.Info($"Conectat la DB cu: {connectionString}");

            try
            {
                var userRepo = new UserRepository(connectionString);
                var eventRepo = new TrackEventRepository(connectionString);
                var participantRepo = new ParticipantRepository(connectionString);
                var registrationRepo = new RegistrationRepository(connectionString);

                IAthleticsServices service = new AthleticsService(userRepo, eventRepo, participantRepo, registrationRepo);
                AbstractServer server = new AthleticsJsonConcurrentServer("127.0.0.1", 55555, service);
                server.Start(); 
            }
            catch (Exception ex)
            {
                log.Fatal("Eroare fatala la pornirea serverului!", ex);
                Console.WriteLine($"A crapat serverul: {ex.Message}");
                Console.ReadLine();
            }
        }
    }
}