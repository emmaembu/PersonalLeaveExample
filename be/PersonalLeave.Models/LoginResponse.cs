using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalLeave.Models
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;

        public bool IsAdmin { get; set; }

        public string Username { get; set; } = string.Empty;
    }
}
