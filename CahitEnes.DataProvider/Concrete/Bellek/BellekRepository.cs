using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using CahitEnes.Core.DataAccess.EntityFramework.Abstract;
using CahitEnes.Core.Entities;

namespace CahitEnes.DataProvider.Concrete.Bellek
{
    // Teknolojiden bağımsızlığın ispatı: aynı sözleşme, veritabanı olmadan bellekte çalışır
    public class BellekRepository<T> : IEntityRepository<T> where T : class, IEntity, new()
    {
        private static readonly List<T> Liste = new List<T>();

        public IList<T> GetAll(Expression<Func<T, bool>> filter = null)
        {
            return filter == null
                ? Liste.ToList()
                : Liste.AsQueryable().Where(filter).ToList();
        }

        public T Get(Expression<Func<T, bool>> filter)
        {
            return Liste.AsQueryable().SingleOrDefault(filter);
        }

        public void Add(T entity)
        {
            entity.Id = Liste.Count == 0 ? 1 : Liste.Max(x => x.Id) + 1;
            Liste.Add(entity);
        }

        public void Update(T entity)
        {
            var index = Liste.FindIndex(x => x.Id == entity.Id);
            Liste[index] = entity;
        }

        public void Delete(T entity)
        {
            Liste.RemoveAll(x => x.Id == entity.Id);
        }

        public void Dispose()
        {
            // Kapatılacak bir bağlantı yok
        }
    }
}
