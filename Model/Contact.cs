using System;
using System.Collections.Generic;
using System.Text;

namespace Contacts_2._0
{
    public class Contact(string name, string number)
    {
        public string Name { get; set; } = name;
        public string Number { get; set; } = number;
    }
}
