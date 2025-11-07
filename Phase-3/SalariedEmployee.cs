/*******************************************************************
* Name: Will Hughes
* Date: 10/25/2025
* Assignment: SDC320 Week 3 Project
*
* This is the SalariedEmployee class that is derived from the Employee
* class. It sets pay to an annual salary.
*/

namespace EmployeeApp
{
    public sealed class SalariedEmployee : Employee
    {
        public decimal AnnualSalary { get; set; }

        public SalariedEmployee(int id, string first, string last, string department, ContactInfo contact, decimal annualSalary)
                : base(id, first, last, department, contact)
        {
            AnnualSalary = annualSalary;
        }

        public override decimal CalculatePay() => AnnualSalary / 12m;
    }
}