using System;
using System.Configuration;
using AthleticsModel.Service;
using AthleticsServer.Repository;
using AthleticsServer.Server;
using AthleticsServer.Service;
using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace AthleticsServer
{
    internal static class Program
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Program));
    
        [STAThread]
        public static void Main(String[] args)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TrackEventDB"]?.ConnectionString;
            var builder = WebApplication.CreateBuilder(args);
            builder.WebHost.ConfigureKestrel(options =>
            {
                options.ListenLocalhost(5000, o => o.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2);
            });
            builder.Services.AddGrpc();
            builder.Services.AddSingleton<IUserRepository>(provider => new UserRepository(connectionString)); 
            builder.Services.AddSingleton<ITrackEventRepository>(provider => new TrackEventRepository(connectionString));
            builder.Services.AddSingleton<IParticipantRepository>(provider => new ParticipantRepository(connectionString));
            builder.Services.AddSingleton<IRegistrationRepository>(provider => new RegistrationRepository(connectionString));
            builder.Services.AddSingleton<IAthleticsServices, AthleticsService>();
            var app = builder.Build();
            app.MapGrpcService<AthleticsGrpcServiceImpl>();
            app.MapGet("/", () => "Serverul gRPC de Atletism ruleaza! Clientii se pot conecta.");
            app.Run();
        }
    }
}