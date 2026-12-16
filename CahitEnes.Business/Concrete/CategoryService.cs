using System.Collections.Generic;
using System.Linq;
using CahitEnes.Business.Abstract;
using CahitEnes.DataProvider.Abstract;
using CahitEnes.DataProvider.Concrete.EntityFramework;
using CahitEnes.DTO.Concrete;
using CahitEnes.DTO.Validators;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.Business.Concrete
{
    public class CategoryService : ServiceBase<Category, CategoryDto>
    {
        // Interface new'lenmez; onu uygulayan EfCategoryDAL sınıfı new'lenir
        public CategoryService() : this(new EfCategoryDAL())
        {
        }

        public CategoryService(ICategoryDAL repository) : base(repository, new CategoryValidator())
        {
        }

        // Projesi olan kategori silinmez
        public override List<string> Delete(int id)
        {
            using (var projects = new EfProjectDAL())
            {
                if (projects.GetAll(x => x.CategoryId == id).Any())
                    return new List<string> { "Bu kategoride proje var, önce projeyi silin" };
            }

            return base.Delete(id);
        }

        protected override int GetId(CategoryDto dto)
        {
            return dto.Id;
        }

        protected override CategoryDto ToDto(Category entity)
        {
            return new CategoryDto
            {
                Id = entity.Id,
                Name = entity.Name
            };
        }

        protected override void ToEntity(CategoryDto dto, Category entity)
        {
            entity.Name = dto.Name;
        }
    }
}
