using AthleticsModel.Domain;

namespace AthleticsServer.Repository;

public interface IParticipantRepository : IRepository<int, Participant>
{
    IEnumerable<Participant> FindByEventAndAgeGroup(int eventId, int minAge, int maxAge);
    public Participant FindByCnp(string cnp);
}