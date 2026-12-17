using CahitEnes.Business.Abstract;
using CahitEnes.DataProvider.Abstract;
using CahitEnes.DataProvider.Concrete.EntityFramework;
using CahitEnes.DTO.Concrete;
using CahitEnes.DTO.Validators;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.Business.Concrete
{
    public class AboutService : ServiceBase<About, AboutDto>
    {
        // Interface new'lenmez; onu uygulayan EfAboutDAL sınıfı new'lenir
        public AboutService() : this(new EfAboutDAL())
        {
        }

        public AboutService(IAboutDAL repository) : base(repository, new AboutValidator())
        {
        }

        protected override int GetId(AboutDto dto)
        {
            return dto.Id;
        }

        protected override AboutDto ToDto(About entity)
        {
            return new AboutDto
            {
                Id = entity.Id,
                FullName = entity.FullName,
                Title = entity.Title,
                Description = entity.Description,
                Email = entity.Email,
                GithubUrl = entity.GithubUrl,
                ImageUrl = entity.ImageUrl
            };
        }

        protected override void ToEntity(AboutDto dto, About entity)
        {
            entity.FullName = dto.FullName;
            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.Email = dto.Email;
            entity.GithubUrl = dto.GithubUrl;
            entity.ImageUrl = dto.ImageUrl;
        }
    }
}
