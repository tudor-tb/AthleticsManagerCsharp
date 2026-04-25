using AthleticsModel.Domain;

namespace AthleticsServer.Repository;

public interface IUserRepository : IRepository<int, User>
{
    User FindByUsernameAndPassword(string username, string password);
}