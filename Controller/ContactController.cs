using System;
using System.Collections.Generic;
using System.Text;

namespace Contacts_2._0
{
    public class ContactController(User user)
    {
        public List<Contact> Contacts { get; set; } = user.contacts;
    }
}
