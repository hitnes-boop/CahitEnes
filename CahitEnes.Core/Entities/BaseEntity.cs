namespace CahitEnes.Core.Entities
{
    // Tüm tablo sınıfları bu sınıftan miras alır. abstract olduğu için new'lenemez.
    public abstract class BaseEntity : IEntity
    {
        public int Id { get; set; }
    }
}
