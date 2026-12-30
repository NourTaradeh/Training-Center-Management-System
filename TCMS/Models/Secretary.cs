using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TCMS.Models
{
    public class Secretary : User
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
