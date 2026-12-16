using System;
using CahitEnes.Core.Entities;

namespace CahitEnes.Entity.Concrete
{
    public class Experience : BaseEntity
    {
        public string Company { get; set; }
        public string Position { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
