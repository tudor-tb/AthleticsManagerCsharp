using AthleticsModel.Domain;

namespace AthleticsServer.Repository;

public interface IRepository<TId, TEntity> where TEntity : Entity<TId>
{
    void Add(TEntity entity);
    void Update(TEntity entity);
    void Delete(TId id);
    TEntity FindById(TId id);
    IEnumerable<TEntity> FindAll();
}