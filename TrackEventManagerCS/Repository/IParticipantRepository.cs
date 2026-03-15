namespace TrackEventManagerCS.Repository;

using System.Collections.Generic;
using Domain;

public interface IParticipantRepository : IRepository<int, Participant>
{
    IEnumerable<Participant> FindByEventAndAgeGroup(int eventId, int minAge, int maxAge);
}