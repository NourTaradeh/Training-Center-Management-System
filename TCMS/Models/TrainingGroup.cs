using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TCMS.Models
{
    public class TrainingGroup
    {
        public int GroupId { get; set; }
        public string Time { get; set; } = "";
        public string Room { get; set; } = "";
        public int CourseId { get; set; }
        public Course? Course { get; set; }
        public ICollection<Trainee> Trainees { get; set; } = new List<Trainee>();
    }
}
