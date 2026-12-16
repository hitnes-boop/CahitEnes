using CahitEnes.Core.DataAccess.EntityFramework.Concrete;
using CahitEnes.DataProvider.Abstract;
using CahitEnes.DataProvider.Concrete.Context;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.DataProvider.Concrete.EntityFramework
{
    // Kodu EfRepositoryBase'den miras alır, ISkillDAL'ı uygular
    public class EfSkillDAL : EfRepositoryBase<Skill, CahitEnesContext>, ISkillDAL
    {
    }
}
