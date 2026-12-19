using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment3efcore.models
{
    internal class catogry
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? ParentCategoryId { get; set; }

        public catogry? ParentCategory { get; set; }

        public ICollection<catogry> SubCategories { get; set; }
            = new HashSet<catogry>();
        public ICollection<course> Courses { get; set; }
    = new HashSet<course>();
    }
}
