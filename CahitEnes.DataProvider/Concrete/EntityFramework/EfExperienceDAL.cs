using CahitEnes.Core.DataAccess.EntityFramework.Concrete;
using CahitEnes.DataProvider.Abstract;
using CahitEnes.DataProvider.Concrete.Context;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.DataProvider.Concrete.EntityFramework
{
    // Kodu EfRepositoryBase'den miras alır, IExperienceDAL'ı uygular
    public class EfExperienceDAL : EfRepositoryBase<Experience, CahitEnesContext>, IExperienceDAL
    {
    }
}
