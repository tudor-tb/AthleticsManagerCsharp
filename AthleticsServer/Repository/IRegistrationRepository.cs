using AthleticsModel.Domain;

namespace AthleticsServer.Repository;

public interface IRegistrationRepository : IRepository<int, Registration>
{
    int CountByEvent(int eventId);
    IEnumerable<Registration> FindByParticipant(int participantId);
    public Registration FindByParticipantAndEvent(int participantId, int eventId);
}