using System.Collections.Generic;
using System.Linq;
using CahitEnes.Core.DataAccess.EntityFramework.Abstract;
using CahitEnes.Core.Entities;
using FluentValidation;

namespace CahitEnes.Business.Abstract
{
    // Ortak işlemler burada yazılır, diğer servisler miras alır
    public abstract class ServiceBase<TEntity, TDto> : IService<TDto>
        where TEntity : BaseEntity, new()
    {
        protected readonly IEntityRepository<TEntity> Repository;
        private readonly IValidator<TDto> _validator;

        protected ServiceBase(IEntityRepository<TEntity> repository, IValidator<TDto> validator)
        {
            Repository = repository;
            _validator = validator;
        }

        protected abstract TDto ToDto(TEntity entity);
        protected abstract void ToEntity(TDto dto, TEntity entity);
        protected abstract int GetId(TDto dto);

        public virtual List<TDto> GetAll()
        {
            return Repository.GetAll().Select(ToDto).ToList();
        }

        public TDto GetById(int id)
        {
            var entity = Repository.Get(x => x.Id == id);
            return entity == null ? default(TDto) : ToDto(entity);
        }

        // Fluent Validation: hata olmasını beklemeden veri önceden kontrol edilir (try-catch yerine)
        public List<string> Save(TDto dto)
        {
            var result = _validator.Validate(dto);
            if (!result.IsValid)
                return result.Errors.Select(x => x.ErrorMessage).ToList();

            var id = GetId(dto);
            var entity = id == 0 ? new TEntity() : Repository.Get(x => x.Id == id);
            if (entity == null)
                return new List<string> { "Kayıt bulunamadı" };

            ToEntity(dto, entity);

            if (id == 0)
                Repository.Add(entity);
            else
                Repository.Update(entity);

            return new List<string>();
        }

        public virtual List<string> Delete(int id)
        {
            var entity = Repository.Get(x => x.Id == id);
            if (entity != null)
                Repository.Delete(entity);

            return new List<string>();
        }

        public virtual void Dispose()
        {
            Repository.Dispose();
        }
    }
}
