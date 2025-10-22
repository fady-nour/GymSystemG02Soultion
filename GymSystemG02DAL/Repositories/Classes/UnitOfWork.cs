using GymSystemG02DAL.Data.Contexts;
using GymSystemG02DAL.Entities;
using GymSystemG02DAL.Repositories.Interfaces;

namespace GymSystemG02DAL.Repositories.Classes
{
    public class UnitOfWork : IUnitWork
    {
        private readonly Dictionary<Type,object> _repositories = new Dictionary<Type, object>();
        private readonly GymuUserDbcontext _dbcontext;

        public UnitOfWork(GymuUserDbcontext dbcontext, ISessionRepository sessionRepository)
        {
            _dbcontext = dbcontext;
            SessionRepository = sessionRepository;
        }

        public ISessionRepository SessionRepository { get; }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            var EntityType = typeof(TEntity);
            if (_repositories.TryGetValue(EntityType, out var repo))
                return (IGenericRepository<TEntity>) repo;
            var NewRepo = new GenericRepository<TEntity>(_dbcontext);
            _repositories[EntityType] = NewRepo;
            return NewRepo;

        }

        public int saveChanges()
        {
          return  _dbcontext.SaveChanges(); 
        }
    }
}
