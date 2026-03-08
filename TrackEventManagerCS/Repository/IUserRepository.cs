namespace TrackEventManagerCS.Repository;

using TrackEventManagerCS.Domain;

public interface IUserRepository : IRepository<int, User>
{
    User FindByUsernameAndPassword(string username, string password);
}