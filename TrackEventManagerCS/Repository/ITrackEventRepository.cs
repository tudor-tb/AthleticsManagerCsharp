namespace TrackEventManagerCS.Repository;

using System.Collections.Generic;
using Domain;

public interface ITrackEventRepository : IRepository<int, TrackEvent>
{
    IEnumerable<TrackEvent> FindByAgeGroup(int minAge, int maxAge);
}