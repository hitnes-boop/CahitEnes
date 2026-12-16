using CahitEnes.Core.DataAccess.EntityFramework.Concrete;
using CahitEnes.DataProvider.Abstract;
using CahitEnes.DataProvider.Concrete.Context;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.DataProvider.Concrete.EntityFramework
{
    // Kodu EfRepositoryBase'den miras alır, ICategoryDAL'ı uygular
    public class EfCategoryDAL : EfRepositoryBase<Category, CahitEnesContext>, ICategoryDAL
    {
    }
}
