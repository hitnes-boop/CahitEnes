namespace CahitEnes.Core.Entities
{
    // Her tablo sınıfının uyması gereken sözleşme: bir Id alanı olmalı
    public interface IEntity
    {
        int Id { get; set; }
    }
}
