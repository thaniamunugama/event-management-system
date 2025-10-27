using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingment_SDAM
{
    internal interface PersonInterface
    {
        string Name { get; set; }
        string Email { get; set; }
        string Password { get; set; }
        string Role { get; set; }
        string TeleNumber { get; set; }
        void Register(Person person, Form form);
        void Login(Person person, Form form);
    }
}
