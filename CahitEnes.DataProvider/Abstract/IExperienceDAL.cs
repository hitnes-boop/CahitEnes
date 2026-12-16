using CahitEnes.Core.DataAccess.EntityFramework.Abstract;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.DataProvider.Abstract
{
    // Experience tablosunun veri erişim sözleşmesi
    public interface IExperienceDAL : IEntityRepository<Experience>
    {
    }
}
