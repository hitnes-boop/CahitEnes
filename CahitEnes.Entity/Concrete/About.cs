using CahitEnes.Core.Entities;

namespace CahitEnes.Entity.Concrete
{
    public class About : BaseEntity
    {
        public string FullName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Email { get; set; }
        public string GithubUrl { get; set; }
        public string ImageUrl { get; set; }
    }
}
