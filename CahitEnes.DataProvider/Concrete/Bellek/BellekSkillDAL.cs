using CahitEnes.DataProvider.Abstract;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.DataProvider.Concrete.Bellek
{
    // SkillService içinde EfSkillDAL yerine bu new'lenerek ispat yapılır
    public class BellekSkillDAL : BellekRepository<Skill>, ISkillDAL
    {
    }
}
