using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment3efcore.models
{
    internal class enrollement
    {
        public DateTime EnrollmentDate { get; set; }
        public decimal ProgressPercentage { get; set; }
        public enrollmentstatus Status { get; set; }
        public decimal? FinalGrade { get; set; }
        public int studentId { get; set; }
        public student Student { get; set; } = null!;

        public int courseId { get; set; }
        public course Course { get; set; } = null!;
    }
}
