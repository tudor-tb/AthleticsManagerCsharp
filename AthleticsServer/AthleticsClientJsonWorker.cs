using System.Net.Sockets;
using System.Text.Json;
using AthleticsModel.Network;
using AthleticsModel.Service;

namespace AthleticsServer;

public class AthleticsClientJsonWorker : IAthleticsObserver
    {
        private readonly IAthleticsServices _service;
        private readonly TcpClient _connection;
        private readonly StreamReader _input;
        private readonly StreamWriter _output;
        private readonly JsonSerializerOptions _jsonOptions;
        
        private volatile bool _connected;

        public AthleticsClientJsonWorker(IAthleticsServices service, TcpClient connection)
        {
            _service = service;
            _connection = connection;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            try
            {
                var stream = _connection.GetStream();
                _output = new StreamWriter(stream) { AutoFlush = true }; 
                _input = new StreamReader(stream);
                _connected = true;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Eroare la initializarea workerului: {e.Message}");
            }
        }

        public void Run()
        {
            while (_connected)
            {
                try
                {
                    string requestLine = _input.ReadLine();
                    if (requestLine == null)
                    {
                        break;
                    }
                    Console.WriteLine($"S-a primit de la client: {requestLine}");

                    Request request = JsonSerializer.Deserialize<Request>(requestLine, _jsonOptions);
                    Response response = HandleRequest(request);

                    if (response != null)
                    {
                        SendResponse(response);
                    }
                }
                catch (Exception e)
                {
                    if (_connected)
                    {
                        Console.WriteLine($"Eroare la procesarea cererii: {e.Message}");
                    }
                    break;
                }
            }

            try
            {
                _input?.Close();
                _output?.Close();
                _connection?.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Eroare la inchiderea conexiunii: {e}");
            }
        }

        private Response HandleRequest(Request request)
        {
            var response = new Response();

            try
            {
                switch (request.Type)
                {
                    case RequestType.LOGIN:
                        Console.WriteLine($"Cerere de Login primita pentru: {request.Username}");
                        var user = _service.Login(request.Username, request.Password, this);
                        response.Type = ResponseType.OK;
                        response.User = user;
                        break;

                    case RequestType.LOGOUT:
                        Console.WriteLine("Cerere de Logout primita.");
                        _service.Logout(request.User, this);
                        response.Type = ResponseType.OK;
                        _connected = false; 
                        break;

                    case RequestType.GET_ALL_EVENTS:
                        Console.WriteLine("Cerere GET_ALL_EVENTS primita.");
                        var events = _service.GetAllTrackEvents().ToArray();
                        response.Type = ResponseType.OK;
                        response.Events = events;
                        break;

                    case RequestType.GET_EVENTS_BY_AGE_GROUP:
                        Console.WriteLine("Cerere GET_EVENTS_BY_AGE_GROUP primita.");
                        var filteredEvents = _service.GetEventsByAgeGroup(request.MinAge, request.MaxAge).ToArray();
                        response.Type = ResponseType.OK;
                        response.Events = filteredEvents;
                        break;

                    case RequestType.GET_PARTICIPANTS:
                        Console.WriteLine("Cerere GET_PARTICIPANTS primita.");
                        var participants = _service.GetParticipantsByEventAndAge(request.EventId, request.MinAge, request.MaxAge).ToArray();
                        response.Type = ResponseType.OK;
                        response.Participants = participants;
                        break;

                    case RequestType.GET_REGISTRATION_COUNT_PARTICIPANT:
                        Console.WriteLine("Cerere GET_REGISTRATION_COUNT primita.");
                        int count = _service.GetRegistrationCountForParticipant(request.ParticipantId);
                        response.Type = ResponseType.OK;
                        response.Count = count;
                        break;

                    case RequestType.GET_REGISTRATION_COUNT_EVENT:
                        Console.WriteLine("Cerere GET_REGISTRATION_COUNT_EVENT primita.");
                        int eventCount = _service.CountRegistrationsForEvent(request.EventId);
                        response.Type = ResponseType.OK;
                        response.Count = eventCount;
                        break;

                    case RequestType.FIND_PARTICIPANT:
                        Console.WriteLine($"Cerere FIND_PARTICIPANT primita pentru CNP: {request.Cnp}");
                        var p = _service.FindParticipantByCnp(request.Cnp);
                        response.Type = ResponseType.OK;
                        response.Participant = p;
                        break;

                    case RequestType.REGISTER_PARTICIPANT:
                        Console.WriteLine("Cerere REGISTER_PARTICIPANT primita.");
                        _service.RegisterParticipant(request.Name, request.Cnp, request.Age, request.SelectedEvents);
                        response.Type = ResponseType.OK;
                        break;

                    case RequestType.ADD_EVENT:
                        Console.WriteLine("Cerere ADD_EVENT primita.");
                        _service.AddEventToParticipant(request.Cnp, request.TrackEvent);
                        response.Type = ResponseType.OK;
                        break;

                    case RequestType.REMOVE_EVENT:
                        Console.WriteLine("Cerere REMOVE_EVENT primita.");
                        _service.RemoveEventFromParticipant(request.Cnp, request.TrackEvent);
                        response.Type = ResponseType.OK;
                        break;

                    case RequestType.GET_EVENT_FOR_AGE:
                        Console.WriteLine("Cerere GET_EVENT_FOR_AGE primita.");
                        var trackEvent = _service.GetEventForAge(request.EventName, request.Age);
                        response.Type = ResponseType.OK;
                        response.TrackEvent = trackEvent;
                        break;

                    default:
                        response.Type = ResponseType.ERROR;
                        response.ErrorMessage = "Request necunoscut!";
                        break;
                }
            }
            catch (Exception e)
            {
                response.Type = ResponseType.ERROR;
                response.ErrorMessage = e.Message;
            }

            return response;
        }

        private void SendResponse(Response response)
        {
            string responseLine = JsonSerializer.Serialize(response, _jsonOptions);
            Console.WriteLine($"Trimitem raspuns la client: {responseLine}");
            
            lock (_output) 
            {
                _output.WriteLine(responseLine);
            }
        }

        public void RegistrationUpdated()
        {
            var response = new Response { Type = ResponseType.UPDATE };
            Console.WriteLine("Notificam clientul despre un update.");
            SendResponse(response);
        }
    }