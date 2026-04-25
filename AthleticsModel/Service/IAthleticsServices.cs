using System.Xml.XPath;

namespace AthleticsModel.Service;
using AthleticsModel.Domain;
public interface IAthleticsServices
{
    User Login(string username, string password, IAthleticsObserver client);
    void Logout(User user, IAthleticsObserver client);
    IEnumerable<TrackEvent> GetAllTrackEvents();
    IEnumerable<TrackEvent> GetEventsByAgeGroup(int minAge, int maxAge);
    IEnumerable<Participant> GetParticipantsByEventAndAge(int eventId, int minAge, int maxAge);
    int GetRegistrationCountForParticipant(int participantId);
    void RegisterParticipant(string name, string nationalId, int age, List<TrackEvent> selectedEvents);
    Participant FindParticipantByCnp(string cnp);
    void AddEventToParticipant(string cnp, TrackEvent trackEvent);
    void RemoveEventFromParticipant(string cnp, TrackEvent trackEvent);
    TrackEvent GetEventForAge(string eventName, int age);
    int CountRegistrationsForEvent(int eventId);
    void SetObserver(IAthleticsObserver observer);
}