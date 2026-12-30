using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TCMS.Models
{
    public class Trainee : User
    {
        public string Phone { get; set; } = "";
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
        public ICollection<TrainingGroup> TrainingGroups { get; set; } = new List<TrainingGroup>();
    }
}
