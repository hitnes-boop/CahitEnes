using CahitEnes.Core.DataAccess.EntityFramework.Abstract;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.DataProvider.Abstract
{
    // Message tablosunun veri erişim sözleşmesi
    public interface IMessageDAL : IEntityRepository<Message>
    {
    }
}
