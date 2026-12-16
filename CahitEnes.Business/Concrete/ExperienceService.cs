using CahitEnes.Business.Abstract;
using CahitEnes.DataProvider.Abstract;
using CahitEnes.DataProvider.Concrete.EntityFramework;
using CahitEnes.DTO.Concrete;
using CahitEnes.DTO.Validators;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.Business.Concrete
{
    public class ExperienceService : ServiceBase<Experience, ExperienceDto>
    {
        // Interface new'lenmez; onu uygulayan EfExperienceDAL sınıfı new'lenir
        public ExperienceService() : this(new EfExperienceDAL())
        {
        }

        public ExperienceService(IExperienceDAL repository) : base(repository, new ExperienceValidator())
        {
        }

        protected override int GetId(ExperienceDto dto)
        {
            return dto.Id;
        }

        protected override ExperienceDto ToDto(Experience entity)
        {
            return new ExperienceDto
            {
                Id = entity.Id,
                Company = entity.Company,
                Position = entity.Position,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate
            };
        }

        protected override void ToEntity(ExperienceDto dto, Experience entity)
        {
            entity.Company = dto.Company;
            entity.Position = dto.Position;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
        }
    }
}
