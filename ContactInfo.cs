/*******************************************************************
* Name: Will Hughes
* Date: 10/25/2025
* Assignment: SDC320 Week 3 Project
*
* This is the ContactInfo class that holds the contact data via composition 
* by the Employee class.
*/

namespace EmployeeApp
{
    public class ContactInfo
    {
        public string Address { get; private set; }
        public string City { get; private set; }
        public string State { get; private set; }
        public string Phone { get; private set; }
        public string Email { get; private set; }

        public ContactInfo(string address, string city, string state, string phone, string email)
        {
            Address = address ?? string.Empty;
            City = city ?? string.Empty;
            State = state ?? string.Empty;
            Phone = phone ?? string.Empty;
            Email = email ?? string.Empty;
        }

        public override string ToString()
                => $"{Address}, {City}, {State}  |  {Phone}  |  {Email}";
    
        }
}
