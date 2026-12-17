using CahitEnes.Core.Entities;

namespace CahitEnes.Entity.Concrete
{
    public class Project : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string GithubUrl { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }

        // Foreign key: her projenin bir kategorisi vardır
        public virtual Category Category { get; set; }
    }
}
