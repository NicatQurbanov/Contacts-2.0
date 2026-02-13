using System;
using System.Collections.Generic;
using System.Text;

namespace Contacts_2._0
{
    public class User(string name, string lastname)
    {
        public string Name { get; set; } = name;
        public string Lastname { get; set; } = lastname;

        public List<Contact> contacts { get; set; } = new List<Contact>();
    }
}
