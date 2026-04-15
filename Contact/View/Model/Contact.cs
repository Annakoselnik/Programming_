using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace View.Model
{
    internal class Contact
    {
        private string _name;
        private string _phoneNumber;
        private string _email;

        public string Name { get { return _name; } set { _name = value ?? string.Empty; } }
        public string PhoneNumber { get { return _phoneNumber; } set { _phoneNumber = value ?? string.Empty; } }
        public string Email { get { return _email; } set { _email = value ?? string.Empty; } }
        
        public Contact()
        {
            Name = string.Empty;
            PhoneNumber = string.Empty;
            Email = string.Empty
        }
    }
}
