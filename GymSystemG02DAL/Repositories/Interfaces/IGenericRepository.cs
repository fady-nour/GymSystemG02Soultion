using GymSystemG02DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemG02DAL.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity,new()
    {
        IEnumerable<TEntity> GetAll(Func<TEntity,bool>? condition=null);

        TEntity? GetById(int Id);
        int Delete(TEntity entity);
        int update(TEntity entity);
        int Add(TEntity entity);

    }
}
