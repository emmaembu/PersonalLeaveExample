using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalLeave.Models
{
    public class EmployeeRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Surname { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;

        public DateTime HireTime { get; set; }
    }
}
