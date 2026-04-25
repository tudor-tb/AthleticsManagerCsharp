using System.Collections.Concurrent;
using AthleticsModel.Domain;
using AthleticsModel.Service;
using AthleticsServer.Repository;

namespace AthleticsServer.Service;

public class AthleticsService: IAthleticsServices
{
    private readonly IUserRepository _userRepo;
    private readonly ITrackEventRepository _eventRepo;
    private readonly IParticipantRepository _participantRepo;
    private readonly IRegistrationRepository _registrationRepo;
    private readonly IDictionary<string, IAthleticsObserver> _loggedClients;
    public AthleticsService(IUserRepository userRepo, ITrackEventRepository eventRepo, IParticipantRepository participantRepo, IRegistrationRepository registrationRepo)
    {
        _userRepo = userRepo;
        _eventRepo = eventRepo;
        _participantRepo = participantRepo;
        _registrationRepo = registrationRepo;
        _loggedClients = new ConcurrentDictionary<string, IAthleticsObserver>();
    }

    public User Login(string username, string password, IAthleticsObserver client)
    {
        var user = _userRepo.FindByUsernameAndPassword(username, password);
        if (user == null)
        {
            throw new Exception("Username sau parola gresita!");
        }
        if (_loggedClients.ContainsKey(user.Username))
        {
            throw new Exception("Utilizatorul este deja logat!");
        }
        _loggedClients[user.Username] = client;
        return user;
    }
    public void Logout(User user, IAthleticsObserver client)
    {
        _loggedClients.Remove(user.Username);
    }
    public IEnumerable<TrackEvent> GetAllTrackEvents()
    {
        return _eventRepo.FindAll();
    }

    public IEnumerable<TrackEvent> GetEventsByAgeGroup(int minAge, int maxAge)
    {
        return _eventRepo.FindByAgeGroup(minAge, maxAge);
    }

    public IEnumerable<Participant> GetParticipantsByEventAndAge(int eventId, int minAge, int maxAge)
    {
        return _participantRepo.FindByEventAndAgeGroup(eventId, minAge, maxAge);
    }

    public int GetRegistrationCountForParticipant(int participantId)
    {
        return _registrationRepo.FindByParticipant(participantId).Count();
    }

    public void RegisterParticipant(string name, string nationalId, int age, List<TrackEvent> selectedEvents)
    {
        if (selectedEvents == null || !selectedEvents.Any())
        {
            throw new ArgumentException("Selectati cel putin o proba!");
        }
        if (selectedEvents.Count > 2)
        {
            throw new ArgumentException("Un copil poate fi inscris la maxim 2 probe!");
        }

        if (_participantRepo.FindByCnp(nationalId) != null)
        {
            throw new InvalidOperationException($"Un participant cu CNP-ul {nationalId} exista deja in sistem!");
        }

        Participant newParticipant = new Participant(nationalId, name, age);
        _participantRepo.Add(newParticipant);

        Participant savedParticipant = _participantRepo.FindByCnp(nationalId);

        if (savedParticipant == null)
        {
            throw new Exception("Eroare la salvarea participantului în baza de date.");
        }

        foreach (var trackEvent in selectedEvents)
        {
            Registration reg = new Registration(savedParticipant, trackEvent, DateTime.Now);
            _registrationRepo.Add(reg);
        }
        NotifyAll();
    }

    public Participant FindParticipantByCnp(string cnp)
    {
        return _participantRepo.FindByCnp(cnp);
    }

    public void AddEventToParticipant(string cnp, TrackEvent trackEvent)
    {
        Participant p = FindParticipantByCnp(cnp);
        if (p == null) 
            throw new ArgumentException("Participantul cu acest CNP nu exista!");

        if (GetRegistrationCountForParticipant(p.Id) >= 2)
        {
            throw new InvalidOperationException("Acest copil este deja inscris la numarul maxim de 2 probe!");
        }

        var existingReg = _registrationRepo.FindByParticipantAndEvent(p.Id, trackEvent.Id);
        if (existingReg != null)
        {
            throw new InvalidOperationException("Copilul este deja inscris la aceasta proba!");
        }

        _registrationRepo.Add(new Registration(p, trackEvent, DateTime.Now));
        NotifyAll();
    }

    public void RemoveEventFromParticipant(string cnp, TrackEvent trackEvent)
    {
        Participant p = FindParticipantByCnp(cnp);
        if (p == null) 
            throw new ArgumentException("Participantul cu acest CNP nu exista!");

        var targetReg = _registrationRepo.FindByParticipantAndEvent(p.Id, trackEvent.Id);

        if (targetReg == null)
        {
            throw new InvalidOperationException("Copilul NU este inscris la aceasta proba!");
        }
        _registrationRepo.Delete(targetReg.Id);
        NotifyAll();
    }

    public TrackEvent GetEventForAge(string eventName, int age)
    {
        var trackEvent = _eventRepo.FindByNameAndAge(eventName, age);
            
        if (trackEvent == null)
        {
            throw new ArgumentException($"Categoria de varsta ({age} ani) nu are voie sa participe la {eventName}!");
        }
        return trackEvent;
    }

    public int CountRegistrationsForEvent(int eventId)
    {
        return _registrationRepo.CountByEvent(eventId);
    }
    private void NotifyAll()
    {
        Task.Run(() =>
        {
            foreach (var client in _loggedClients.Values)
            {
                try
                {
                    client.RegistrationUpdated();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Eroare la notificarea unui client: {ex.Message}");
                }
            }
        });
    }

    public void SetObserver(IAthleticsObserver observer)
    {
        throw new NotImplementedException();
    }
}