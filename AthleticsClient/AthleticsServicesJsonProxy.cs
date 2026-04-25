using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Text.Json;
using AthleticsModel.Domain;
using AthleticsModel.Network;
using AthleticsModel.Service;
namespace TrackEventManagerCS;
public class AthleticsServicesJsonProxy : IAthleticsServices
    {
        private readonly string _host;
        private readonly int _port;
        private IAthleticsObserver _client;
        
        private TcpClient _connection;
        private StreamReader _input;
        private StreamWriter _output;
        
        private BlockingCollection<Response> _responses;
        private volatile bool _finished;

        private readonly JsonSerializerOptions _jsonOptions;

        public AthleticsServicesJsonProxy(string host, int port)
        {
            _host = host;
            _port = port;
            _responses = new BlockingCollection<Response>();
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        private void InitializeConnection()
        {
            try
            {
                _connection = new TcpClient(_host, _port);
                var stream = _connection.GetStream();
                _output = new StreamWriter(stream) { AutoFlush = true }; 
                _input = new StreamReader(stream);
                _finished = false;
                
                StartReader();
            }
            catch (Exception e)
            {
                throw new Exception("Eroare la conectarea la server: " + e.Message);
            }
        }

        private void CloseConnection()
        {
            _finished = true;
            try
            {
                _input?.Close();
                _output?.Close();
                _connection?.Close();
                _client = null;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        private void SendRequest(Request request)
        {
            try
            {
                string jsonRequest = JsonSerializer.Serialize(request, _jsonOptions);
                _output.WriteLine(jsonRequest);
            }
            catch (Exception e)
            {
                throw new Exception("Eroare la trimiterea request-ului: " + e.Message);
            }
        }

        private Response ReadResponse()
        {
            return _responses.Take(); 
        }
        public User Login(string username, string password, IAthleticsObserver client)
        {
            InitializeConnection();
            _client = client;

            var req = new Request
            {
                Type = RequestType.LOGIN,
                Username = username,
                Password = password
            };

            SendRequest(req);
            Response response = ReadResponse();
            
            if (response.Type == ResponseType.ERROR)
            {
                CloseConnection();
                throw new Exception(response.ErrorMessage);
            }

            return response.User;
        }

        public IEnumerable<TrackEvent> GetAllTrackEvents()
        {
            SendRequest(new Request { Type = RequestType.GET_ALL_EVENTS });
            Response response = ReadResponse();
            
            if (response.Type == ResponseType.ERROR) throw new Exception(response.ErrorMessage);
            return response.Events;
        }
        public void Logout(User user, IAthleticsObserver client)
        {
             SendRequest(new Request { Type = RequestType.LOGOUT, User = user });
             Response response = ReadResponse();
             CloseConnection();
             if (response.Type == ResponseType.ERROR) throw new Exception(response.ErrorMessage);
        }

        public int GetRegistrationCountForParticipant(int participantId)
        { 
            SendRequest(new Request { Type = RequestType.GET_REGISTRATION_COUNT_PARTICIPANT, ParticipantId = participantId });
            Response response = ReadResponse();
            if (response.Type == ResponseType.ERROR) throw new Exception(response.ErrorMessage);
            return response.Count;
        }

        public void RegisterParticipant(string name, string nationalId, int age, List<TrackEvent> selectedEvents)
        {
            var req = new Request
            {
                Type = RequestType.REGISTER_PARTICIPANT,
                Name = name,
                Cnp = nationalId,
                Age = age,
                SelectedEvents = selectedEvents
            };
            SendRequest(req);
            Response response = ReadResponse();
            if (response.Type == ResponseType.ERROR) throw new Exception(response.ErrorMessage);
        }

        public Participant FindParticipantByCnp(string cnp)
        {
            SendRequest(new Request { Type = RequestType.FIND_PARTICIPANT, Cnp = cnp });
            Response response = ReadResponse();
            if (response.Type == ResponseType.ERROR) throw new Exception(response.ErrorMessage);
            return response.Participant;
        }

        public void AddEventToParticipant(string cnp, TrackEvent trackEvent)
        {
            var req = new Request
            {
                Type = RequestType.ADD_EVENT,
                Cnp = cnp,
                TrackEvent = trackEvent
            };
            SendRequest(req);
            Response response = ReadResponse();
            if (response.Type == ResponseType.ERROR) throw new Exception(response.ErrorMessage);
        }

        public void RemoveEventFromParticipant(string cnp, TrackEvent trackEvent)
        {
            var req = new Request
            {
                Type = RequestType.REMOVE_EVENT,
                Cnp = cnp,
                TrackEvent = trackEvent
            };
            SendRequest(req);
            Response response = ReadResponse();
            if (response.Type == ResponseType.ERROR) throw new Exception(response.ErrorMessage);
        }
        public TrackEvent GetEventForAge(string eventName, int age)
        {
            var req = new Request
            {
                Type = RequestType.GET_EVENT_FOR_AGE,
                EventName = eventName,
                Age = age
            };
            SendRequest(req);
            Response response = ReadResponse();
            if (response.Type == ResponseType.ERROR) throw new Exception(response.ErrorMessage);
            return response.TrackEvent;
        }

        public int CountRegistrationsForEvent(int eventId)
        {
            var req = new Request
            {
                Type = RequestType.GET_REGISTRATION_COUNT_EVENT,
                EventId = eventId
            };
            SendRequest(req);
            Response response = ReadResponse();
            if (response.Type == ResponseType.ERROR) throw new Exception(response.ErrorMessage);
            return response.Count;
        }

        public IEnumerable<TrackEvent> GetEventsByAgeGroup(int minAge, int maxAge)
        {
            var req = new Request
            {
                Type = RequestType.GET_EVENTS_BY_AGE_GROUP,
                MinAge = minAge,
                MaxAge = maxAge
            };
            SendRequest(req);
            Response response = ReadResponse();
            if (response.Type == ResponseType.ERROR) throw new Exception(response.ErrorMessage);
            return response.Events;
        }
        public IEnumerable<Participant> GetParticipantsByEventAndAge(int eventId, int minAge, int maxAge)
        { 
            var req = new Request
            {
                Type = RequestType.GET_PARTICIPANTS,
                EventId = eventId,
                MinAge = minAge,
                MaxAge = maxAge
            };
            SendRequest(req);
            Response response = ReadResponse();
            if (response.Type == ResponseType.ERROR) throw new Exception(response.ErrorMessage);
            return response.Participants;
        }

        private void StartReader()
        {
            Thread tw = new Thread(RunReader);
            tw.IsBackground = true;
            tw.Start();
        }
        private void RunReader()
        {
            while (!_finished)
            {
                try
                {
                    string responseLine = _input.ReadLine();
                    if (responseLine == null)
                    {
                        Console.WriteLine("Conexiunea cu serverul s-a inchis.");
                        break;
                    }

                    Console.WriteLine("S-a primit de la server: " + responseLine);
                    Response response = JsonSerializer.Deserialize<Response>(responseLine, _jsonOptions);

                    if (response.Type == ResponseType.UPDATE)
                    {
                        try
                        {
                            _client?.RegistrationUpdated();
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                        }
                    }
                    else
                    {
                        _responses.Add(response);
                    }
                }
                catch (Exception e)
                {
                    if (!_finished)
                    {
                        Console.WriteLine("Eroare la citirea de pe server: " + e.Message);
                    }
                }
            }
        }
        public void SetObserver(IAthleticsObserver observer)
        {
            _client = observer;
        }
    }