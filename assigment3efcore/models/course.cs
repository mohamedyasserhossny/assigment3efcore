using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment3efcore.models
{
    internal class course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public courselevel Level { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishedDate { get; set; }
        public int instractorid { set; get; }
        public instractor instractor { set; get; }

        public int catogryid { get; set; }

        public catogry Category { get; set; } = null!;
        public ICollection<enrollement> Enrollments { get; set; } = new HashSet<enrollement>();
    }
}
