using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsAssignmentModule6
{
    // This class acts as a container (a List) due to the fact that it inherits from List. 
    // It can only hold Contact objects because of the generic type parameter <Contact>. 
    public class ContactGroup : List<Contact>
    {
        // The GroupName property is used to store the name of the contact group, which can be used for display purposes in the user interface.
        public string GroupName { get; set; }

        // The constructor takes two params: groupName (a string representing the name of the contract group) and contacts (a List of Contact objects representing the contacts that belong to the group).
        // Base(contracts) is the same as super(contacts) in Java. It calls the constructor of the base class (List<Contact>)
        // and passes the contacts parameter to it, which initializes the list with the provided contacts. 
        public ContactGroup(string groupName, List<Contact> contacts) : base(contacts)
        {
            this.GroupName = groupName;
           
        }
    }
}
