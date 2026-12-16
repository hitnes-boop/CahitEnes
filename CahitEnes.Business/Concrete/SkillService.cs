using CahitEnes.Business.Abstract;
using CahitEnes.DataProvider.Abstract;
using CahitEnes.DataProvider.Concrete.EntityFramework;
using CahitEnes.DTO.Concrete;
using CahitEnes.DTO.Validators;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.Business.Concrete
{
    public class SkillService : ServiceBase<Skill, SkillDto>
    {
        // Interface new'lenmez; onu uygulayan EfSkillDAL sınıfı new'lenir
        public SkillService() : this(new EfSkillDAL())
        {
        }

        public SkillService(ISkillDAL repository) : base(repository, new SkillValidator())
        {
        }

        protected override int GetId(SkillDto dto)
        {
            return dto.Id;
        }

        protected override SkillDto ToDto(Skill entity)
        {
            return new SkillDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Level = entity.Level
            };
        }

        protected override void ToEntity(SkillDto dto, Skill entity)
        {
            entity.Name = dto.Name;
            entity.Level = dto.Level;
        }
    }
}
