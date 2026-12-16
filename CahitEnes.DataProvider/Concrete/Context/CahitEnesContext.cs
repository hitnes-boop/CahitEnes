using System.Data.Entity;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.DataProvider.Concrete.Context
{
    // Entity Framework ile SQL Server bağlantısı. Migration kullanılmıyor.
    public class CahitEnesContext : DbContext
    {
        static CahitEnesContext()
        {
            // Veritabanı yoksa tablolarla birlikte oluşturulur
            Database.SetInitializer(new DatabaseInitializer());
        }

        // Bağlantı cümlesi Web.config dosyasındaki "CahitEnesDb" adından okunur
        public CahitEnesContext() : base("name=CahitEnesDb")
        {
        }

        public DbSet<About> Abouts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Message> Messages { get; set; }
    }
}
