using CahitEnes.Core.DataAccess.EntityFramework.Concrete;
using CahitEnes.DataProvider.Abstract;
using CahitEnes.DataProvider.Concrete.Context;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.DataProvider.Concrete.EntityFramework
{
    // Kodu EfRepositoryBase'den miras alır, IProjectDAL'ı uygular
    public class EfProjectDAL : EfRepositoryBase<Project, CahitEnesContext>, IProjectDAL
    {
    }
}
