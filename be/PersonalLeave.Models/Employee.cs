using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalLeave.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Surname { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;

        public DateTime HireTime { get; set; }

        public int AnnualLeaveDays { get; set; }

        public int WorkYears { get; set; }

    }
}
