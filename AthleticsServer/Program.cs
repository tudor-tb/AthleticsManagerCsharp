using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Configuration;
using AthleticsModel.Service;
using AthleticsServer.Repository;
using AthleticsServer.Server;
using AthleticsServer.Service;
using log4net;
using log4net.Config;
using System.Threading.Tasks;

namespace AthleticsServer
{
    internal static class Program
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Program));
    
        static void Main(string[] args)
        {
            XmlConfigurator.Configure();

            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["TrackEventDB"]?.ConnectionString;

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
                var participantRepo = new ParticipantOrmRepository();
                var registrationRepo = new RegistrationOrmRepository();

                IAthleticsServices service = new AthleticsService(userRepo, eventRepo, participantRepo, registrationRepo);

                // Task.Run(() => 
                // {
                //     AbstractServer server = new AthleticsJsonConcurrentServer("127.0.0.1", 55555, service);
                //     server.Start(); 
                // });

                var builder = WebApplication.CreateBuilder(args);
                builder.Services.AddControllers();
                builder.Services.AddSingleton<ITrackEventRepository>(eventRepo);
                var app = builder.Build();

                app.MapControllers();

                log.Info("Pornire server REST...");
                app.Run(); 
            }
            catch (Exception ex)
            {
                log.Fatal("Eroare fatala la pornirea serverelor!", ex);
                Console.WriteLine($"A crapat serverul: {ex.Message}");
                Console.ReadLine();
            }
        }
    }
}