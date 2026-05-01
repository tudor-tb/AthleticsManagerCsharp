using AthleticsModel.Domain;
using AthleticsModel.Service;
using AthleticsServer.grpc; 
using Grpc.Core;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AthleticsServer
{
    public class GrpcObserver : IAthleticsObserver
    {
        private readonly IServerStreamWriter<Response> _responseStream;

        public GrpcObserver(IServerStreamWriter<Response> responseStream)
        {
            _responseStream = responseStream;
        }

        public void RegistrationUpdated()
        {
            try
            {
                var response = new Response { Type = ProtoResponseType.Update };
                _responseStream.WriteAsync(response).Wait();
            }
            catch (Exception e)
            {
                Console.WriteLine("Eroare la trimiterea update-ului prin gRPC: " + e.Message);
            }
        }
    }

    public class AthleticsGrpcServiceImpl : grpc.AthleticsService.AthleticsServiceBase
    {
        private readonly IAthleticsServices _serverImpl;

        public AthleticsGrpcServiceImpl(IAthleticsServices serverImpl)
        {
            _serverImpl = serverImpl;
        }

        public override Task<Response> SendRequest(Request request, ServerCallContext context)
        {
            var response = new Response();
            try
            {
                switch (request.Type)
                {
                    case ProtoRequestType.GetAllEvents:
                        var events = _serverImpl.GetAllTrackEvents();
                        response.Type = ProtoResponseType.Ok;
                        response.Events.AddRange(events.Select(e => new ProtoTrackEvent { Id = e.Id, Name = e.Name, MinAge = e.MinAge, MaxAge = e.MaxAge }));
                        break;

                    case ProtoRequestType.GetEventsByAgeGroup:
                        var filteredEvents = _serverImpl.GetEventsByAgeGroup(request.MinAge, request.MaxAge);
                        response.Type = ProtoResponseType.Ok;
                        response.Events.AddRange(filteredEvents.Select(e => new ProtoTrackEvent { Id = e.Id, Name = e.Name, MinAge = e.MinAge, MaxAge = e.MaxAge }));
                        break;

                    case ProtoRequestType.GetParticipants:
                        var participants = _serverImpl.GetParticipantsByEventAndAge(request.EventId, request.MinAge, request.MaxAge);
                        response.Type = ProtoResponseType.Ok;
                        response.Participants.AddRange(participants.Select(p => new ProtoParticipant { Id = p.Id, Name = p.Name, NationalID = p.NationalID, Age = p.Age }));
                        break;

                    case ProtoRequestType.GetRegistrationCountParticipant:
                        int countP = _serverImpl.GetRegistrationCountForParticipant(request.ParticipantId);
                        response.Type = ProtoResponseType.Ok;
                        response.Count = countP;
                        break;

                    case ProtoRequestType.GetRegistrationCountEvent:
                        int countE = _serverImpl.CountRegistrationsForEvent(request.EventId);
                        response.Type = ProtoResponseType.Ok;
                        response.Count = countE;
                        break;

                    case ProtoRequestType.FindParticipant:
                        var p = _serverImpl.FindParticipantByCnp(request.NationalID);
                        response.Type = ProtoResponseType.Ok;
                        if (p != null)
                        {
                            response.Participant = new ProtoParticipant { Id = p.Id, Name = p.Name, NationalID = p.NationalID, Age = p.Age };
                        }
                        break;

                    case ProtoRequestType.RegisterParticipant:
                        var selectedEvents = request.SelectedEvents.Select(e => new TrackEvent(e.Name, e.Distance, e.MinAge, e.MaxAge){ 
                            Id = e.Id
                        }).ToList();
                        _serverImpl.RegisterParticipant(request.Name, request.NationalID, request.Age, selectedEvents);
                        response.Type = ProtoResponseType.Ok;
                        break;

                    case ProtoRequestType.AddEvent:
                        var eventToAdd = new TrackEvent(request.TrackEvent.Name, request.TrackEvent.Distance, request.TrackEvent.MinAge, request.TrackEvent.MaxAge) 
                        { 
                            Id = request.TrackEvent.Id 
                        };
                        _serverImpl.AddEventToParticipant(request.NationalID, eventToAdd);
                        response.Type = ProtoResponseType.Ok;
                        break;

                    case ProtoRequestType.RemoveEvent:
                        var eventToRemove = new TrackEvent(request.TrackEvent.Name, request.TrackEvent.Distance, request.TrackEvent.MinAge, request.TrackEvent.MaxAge) 
                        { 
                            Id = request.TrackEvent.Id 
                        };
                        _serverImpl.RemoveEventFromParticipant(request.NationalID, eventToRemove);
                        response.Type = ProtoResponseType.Ok;
                        break;

                    case ProtoRequestType.GetEventForAge:
                        var evAge = _serverImpl.GetEventForAge(request.EventName, request.Age);
                        response.Type = ProtoResponseType.Ok;
                        response.TrackEvent = new ProtoTrackEvent { Id = evAge.Id, Name = evAge.Name, MinAge = evAge.MinAge, MaxAge = evAge.MaxAge };
                        break;

                    default:
                        response.Type = ProtoResponseType.Error;
                        response.ErrorMessage = "Request invalid sau nesuportat in SendRequest!";
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nEroare {ex.Message}\n{ex.StackTrace}\n");
                response.Type = ProtoResponseType.Error;
                response.ErrorMessage = ex.Message;
            }

            return Task.FromResult(response);
        }

        public override async Task SubscribeToUpdates(ProtoUser request, IServerStreamWriter<Response> responseStream, ServerCallContext context)
        {
            var grpcObserver = new GrpcObserver(responseStream);
            User loggedUser = null;

            try
            {
                loggedUser = _serverImpl.Login(request.Username, request.Password, grpcObserver);
                await responseStream.WriteAsync(new Response { Type = ProtoResponseType.Ok, User = new ProtoUser { Username = loggedUser.Username } });
                while (!context.CancellationToken.IsCancellationRequested)
                {
                    await Task.Delay(2000, context.CancellationToken); 
                }
            }
            catch (Exception e)
            {   
                if (loggedUser == null) 
                {
                    await responseStream.WriteAsync(new Response { Type = ProtoResponseType.Error, ErrorMessage = e.Message });
                }
            }
            finally
            {
                if (loggedUser != null)
                {
                    _serverImpl.Logout(loggedUser, grpcObserver);
                }
            }
        }
    }
}