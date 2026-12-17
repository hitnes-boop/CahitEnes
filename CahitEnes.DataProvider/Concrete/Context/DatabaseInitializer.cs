using System;
using System.Data.Entity;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.DataProvider.Concrete.Context
{
    public class DatabaseInitializer : CreateDatabaseIfNotExists<CahitEnesContext>
    {
        // Veritabanı ilk oluştuğunda eklenen başlangıç verileri
        protected override void Seed(CahitEnesContext context)
        {
            context.Abouts.Add(new About
            {
                FullName = "Cahit Enes Hosanlı",
                Title = "Yazılım Geliştirici Adayı",
                Description = "Ben Cahit Enes Hosanlı. Manisa Celal Bayar Üniversitesi'nde Bilgisayar Programcılığı okuyorum. Yazılım geliştirmeyle ilgileniyor, C#, ASP.NET ve veritabanı konularında kendimi geliştiriyorum.",
                Email = "eneshosanli60@gmail.com",
                GithubUrl = "https://github.com/hitnes-boop",
                ImageUrl = "Content/foto.jpg"
            });

            var web = new Category { Name = "Web" };
            var mobil = new Category { Name = "Mobil Uygulama" };
            var uygulama = new Category { Name = "Uygulama" };
            context.Categories.Add(web);
            context.Categories.Add(mobil);
            context.Categories.Add(uygulama);

            context.Projects.Add(new Project { Title = "AlerjenHat", Description = "Üretim sistemindeki ürünlerin hangisinde alerjen olduğunu, daha önce hangisinde bulunduğunu ve hangi temizliğin gerektiğini söyleyen uygulama.", Category = uygulama, ImageUrl = "Content/projeler/alerjenhat.jpg" });
            context.Projects.Add(new Project { Title = "Randevu Planım", Description = "Kullanıcıların randevu seçip saat ve ödeme atayabildiği mobil uygulama.", Category = mobil, ImageUrl = "Content/projeler/randevu.jpg" });
            context.Projects.Add(new Project { Title = "Akıllı Tarım", Description = "Çiftçilerin toprak parseli seçip hangi parsele ne ekebileceğini gördüğü web sitesi.", Category = web, ImageUrl = "Content/projeler/tarim.jpg" });

            context.Skills.Add(new Skill { Name = "C#", Level = 70 });
            context.Skills.Add(new Skill { Name = "ASP.NET", Level = 60 });
            context.Skills.Add(new Skill { Name = "MSSQL", Level = 55 });
            context.Skills.Add(new Skill { Name = "HTML / CSS", Level = 65 });

            context.Experiences.Add(new Experience
            {
                Company = "Manisa Celal Bayar Üniversitesi",
                Position = "Bilgisayar Programcılığı Öğrencisi",
                StartDate = new DateTime(2025, 9, 1)
            });

            context.SaveChanges();
        }
    }
}
