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
        void Delete(TEntity entity);
        void  update(TEntity entity);
        void Add(TEntity entity);


    }
}
