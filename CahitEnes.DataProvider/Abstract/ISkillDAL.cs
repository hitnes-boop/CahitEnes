using CahitEnes.Core.DataAccess.EntityFramework.Abstract;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.DataProvider.Abstract
{
    // Skill tablosunun veri erişim sözleşmesi
    public interface ISkillDAL : IEntityRepository<Skill>
    {
    }
}
