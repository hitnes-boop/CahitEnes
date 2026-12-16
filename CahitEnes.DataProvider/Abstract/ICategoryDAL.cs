using CahitEnes.Core.DataAccess.EntityFramework.Abstract;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.DataProvider.Abstract
{
    // Category tablosunun veri erişim sözleşmesi
    public interface ICategoryDAL : IEntityRepository<Category>
    {
    }
}
