using GymSystemG02DAL.Data.Contexts;
using GymSystemG02DAL.Entities;
using GymSystemG02DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly GymuUserDbcontext _dbcontext;

        public GenericRepository(GymuUserDbcontext dbcontext) 
        {
            _dbcontext = dbcontext;
        }
        public int Add(TEntity entity)
        {
            _dbcontext.Set<TEntity>().Add(entity);
            return _dbcontext.SaveChanges();
        }

        public int Delete(TEntity entity)
        {
            _dbcontext.Set<TEntity>().Remove(entity);
            return _dbcontext.SaveChanges();
        }
        public IEnumerable<TEntity> GetAll(Func<TEntity, bool>? condition = null)
        {
            if (condition == null)
               return _dbcontext.Set<TEntity>().ToList();
            else
               return _dbcontext.Set<TEntity>().Where(condition).ToList();
            
        }
        public TEntity? GetById(int Id)
        {
            return _dbcontext.Set<TEntity>().Find(Id);
        }

        public int update(TEntity entity)
        {
            _dbcontext.Set<TEntity>().Update(entity);
            return _dbcontext.SaveChanges();
        }
    }
}
