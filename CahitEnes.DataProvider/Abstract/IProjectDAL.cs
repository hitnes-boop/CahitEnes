using CahitEnes.Core.DataAccess.EntityFramework.Abstract;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.DataProvider.Abstract
{
    // Project tablosunun veri erişim sözleşmesi
    public interface IProjectDAL : IEntityRepository<Project>
    {
    }
}
