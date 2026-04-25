using AthleticsModel.Domain;

namespace AthleticsServer.Repository;

public interface ITrackEventRepository : IRepository<int, TrackEvent>
{
    IEnumerable<TrackEvent> FindByAgeGroup(int minAge, int maxAge);
    public TrackEvent FindByNameAndAge(string name, int age);
}