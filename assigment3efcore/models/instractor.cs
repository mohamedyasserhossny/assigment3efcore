using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment3efcore.models
{
    internal class instractor
    {
        public int InstructorId { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string? Bio { get; set; }

        public DateTime JoinedDate { get; set; }
        public ICollection<course> courses { set; get; } = new HashSet<course>();
    }
}
