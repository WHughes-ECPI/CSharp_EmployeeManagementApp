/*******************************************************************
* Name: Will Hughes
* Date: 10/25/2025
* Assignment: SDC320 Week 3 Project
*
* This is the HourlyEmployee class derived from the Employee class.
* It sets pay to an hourly basis with calculation for OT included.
*/

namespace EmployeeApp
{
    public sealed class HourlyEmployee : Employee
    {
        public decimal HourlyRate { get; set; }
        public double HoursWorked { get; set; }

        public HourlyEmployee(int id, string first, string last, string department, ContactInfo contact, decimal hourlyRate, double hoursWorked)
                : base(id, first, last, department, contact)
        {
            HourlyRate = hourlyRate;
            HoursWorked = hoursWorked;
        }

        public override decimal CalculatePay()
        {
            var straight = (decimal)System.Math.Min(40.0, HoursWorked) * HourlyRate;
            var overtimeHours = System.Math.Max(0.0, HoursWorked - 40.0);
            var overtime = (decimal)overtimeHours * HourlyRate * 1.5m;
            return straight + overtime;
        }
    }
}