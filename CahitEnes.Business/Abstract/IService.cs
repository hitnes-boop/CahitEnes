using System;
using System.Collections.Generic;

namespace CahitEnes.Business.Abstract
{
    // UI katmanının iş katmanından isteyebileceği işlemler
    public interface IService<TDto> : IDisposable
    {
        List<TDto> GetAll();
        TDto GetById(int id);
        List<string> Save(TDto dto);    // boş liste = başarılı
        List<string> Delete(int id);
    }
}
