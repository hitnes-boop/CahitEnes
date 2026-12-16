using System;
using CahitEnes.Core.Entities;

namespace CahitEnes.Entity.Concrete
{
    public class Message : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
