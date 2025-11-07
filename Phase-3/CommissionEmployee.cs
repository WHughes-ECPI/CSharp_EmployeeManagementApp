/*******************************************************************
* Name: Will Hughes
* Date: 10/25/2025
* Assignment: SDC320 Week 3 Project
*
* This is the CommissionEmployee class derived from the Employee class.
* This class sets the base pay and commission rate per sales for compensation.
*/

namespace EmployeeApp
{
    public sealed class CommissionEmployee : Employee
    {
        private decimal _commissionRate;
        public decimal BasePay { get; set; }
        public decimal CommissionRate
        {
            get => _commissionRate;
            set => _commissionRate = value < 0m ? 0m : (value > 1m ? 1m : value);
        }

        public decimal SalesTotal { get; set; }

        public CommissionEmployee(int id, string first, string last, string department, ContactInfo contact,
                decimal basePay, decimal commissionRate, decimal salesTotal)
                : base(id, first, last, department, contact)
        {
            BasePay = basePay;
            CommissionRate = commissionRate;
            SalesTotal = salesTotal;
        }

        public override decimal CalculatePay() => BasePay + (SalesTotal * CommissionRate);
    }
}