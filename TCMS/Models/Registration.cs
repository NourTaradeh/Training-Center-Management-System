using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TCMS.Models
{
    public class Registration
    {
        public int TraineeId { get; set; }
        public Trainee? Trainee { get; set; }
        public int CourseId { get; set; }
        public Course? Course { get; set; }
        public DateTime RegistrationDate { get; set; }
        public double? Result { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
