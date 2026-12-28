using System.Collections.Generic;
using System.IO;
using System.Linq;
using CahitEnes.Business.Abstract;
using CahitEnes.DataProvider.Abstract;
using CahitEnes.DataProvider.Concrete.EntityFramework;
using CahitEnes.DTO.Concrete;
using CahitEnes.DTO.Validators;
using CahitEnes.Entity.Concrete;

namespace CahitEnes.Business.Concrete
{
    public class ProjectService : ServiceBase<Project, ProjectDto>
    {
        // Interface new'lenmez; onu uygulayan EfProjectDAL sınıfı new'lenir
        public ProjectService() : this(new EfProjectDAL())
        {
        }

        public ProjectService(IProjectDAL repository) : base(repository, new ProjectValidator())
        {
        }

        // Listede kategori adını da göstermek için
        public override List<ProjectDto> GetAll()
        {
            var list = base.GetAll();

            using (var categories = new EfCategoryDAL())
            {
                var all = categories.GetAll();
                foreach (var project in list)
                {
                    var category = all.FirstOrDefault(x => x.Id == project.CategoryId);
                    project.CategoryName = category == null ? "" : category.Name;
                }
            }

            return list;
        }

        // Projenin ekran görüntüleri, görseliyle aynı adı taşıyan klasörde durur.
        // Örnek: Content/projeler/tarim.jpg -> Content/projeler/tarim klasörü
        // "01 Ana Sayfa.jpg" dosyasında 01 sırayı, kalanı başlığı belirler.
        public List<ProjectImageDto> GetImages(ProjectDto project, string siteFolder)
        {
            var images = new List<ProjectImageDto>();
            if (string.IsNullOrEmpty(project.ImageUrl) || !project.ImageUrl.StartsWith("Content/projeler/"))
                return images;

            var folderUrl = project.ImageUrl.Replace(".jpg", "");
            var folder = Path.Combine(siteFolder, folderUrl);
            if (!Directory.Exists(folder))
                return images;

            foreach (var file in Directory.GetFiles(folder, "*.jpg").OrderBy(x => x))
            {
                images.Add(new ProjectImageDto
                {
                    Title = Path.GetFileNameWithoutExtension(file).Substring(3),
                    Url = folderUrl + "/" + Path.GetFileName(file)
                });
            }

            return images;
        }

        protected override int GetId(ProjectDto dto)
        {
            return dto.Id;
        }

        protected override ProjectDto ToDto(Project entity)
        {
            return new ProjectDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                GithubUrl = entity.GithubUrl,
                ImageUrl = entity.ImageUrl,
                CategoryId = entity.CategoryId
            };
        }

        protected override void ToEntity(ProjectDto dto, Project entity)
        {
            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.GithubUrl = dto.GithubUrl;
            entity.ImageUrl = dto.ImageUrl;
            entity.CategoryId = dto.CategoryId;
        }
    }
}
