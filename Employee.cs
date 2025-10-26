/*******************************************************************
* Name: Will Hughes
* Date: 10/25/2025
* Assignment: SDC320 Week 3 Project
*
* This is the Employee class that acts as the base class
* utilizting polymorphic CalculatePay()
*/

namespace EmployeeApp
{
    public abstract class Employee : IRecordDisplay
    {
        //Protected to allow derived class access while preserving encapsulation
        public int EmployeeID { get; protected set; }
        public string FirstName { get; protected set; }
        public string LastName { get; protected set; }
        public string Department { get; protected set; }
        public ContactInfo Contact { get; protected set; }

        protected Employee(int id, string first, string last, string department, ContactInfo contact)
        {
            if (id < 0) throw new ArgumentOutOfRangeException(nameof(id));
            EmployeeID = id;
            FirstName = first ?? string.Empty;
            LastName = last ?? string.Empty;
            Department = Department ?? string.Empty;
            Contact = contact ?? new ContactInfo("", "", "", "", "");
        }

        public string GetFullName() => $"{FirstName} {LastName}".Trim();

        public void UpdateIdentity(string first, string last, string department, ContactInfo contact)
        {
            //Checks if entry is blank to ignore changing data value in parameter
            if (!string.IsNullOrWhiteSpace(first)) FirstName = first;
            if (!string.IsNullOrWhiteSpace(last)) LastName = last;
            if (!string.IsNullOrWhiteSpace(department)) Department = department;
            if (contact != null) Contact = contact;
        }

        // Abstract functions that derived classes must implement
        public abstract decimal CalculatePay();

        public virtual string ToDisplayRow()
        {
            return string.Format(
                    "{0,-3}|  {1,-11}|  {2,-20}|  {3,-11}|  {4,10:C}  |  {5}",
                    EmployeeID,
                    GetType().Name,
                    GetFullName(),
                    Department,
                    CalculatePay(),
                    Contact.ToString()
            );
        }

        public override string ToString() => ToDisplayRow();
    }
}