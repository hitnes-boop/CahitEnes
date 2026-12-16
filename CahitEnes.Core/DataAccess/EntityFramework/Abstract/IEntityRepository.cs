using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using CahitEnes.Core.Entities;

namespace CahitEnes.Core.DataAccess.EntityFramework.Abstract
{
    // Repository sözleşmesi: veriyle NE yapılacağını söyler, NASIL yapılacağını söylemez.
    public interface IEntityRepository<T> : IDisposable where T : class, IEntity, new()
    {
        IList<T> GetAll(Expression<Func<T, bool>> filter = null);
        T Get(Expression<Func<T, bool>> filter);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
