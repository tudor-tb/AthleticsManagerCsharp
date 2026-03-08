namespace TrackEventManagerCS.Repository;

using System.Collections.Generic;
using Domain;

public interface IRegistrationRepository : IRepository<int, Registration>
{
    int CountByEvent(int eventId);
    IEnumerable<Registration> FindByParticipant(int participantId);
}