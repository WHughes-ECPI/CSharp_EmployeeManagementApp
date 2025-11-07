/*******************************************************************
* Name: Will Hughes
* Date: 10/25/2025
* Assignment: SDC320 Week 3 Project
*
* This is the EmployeeManager class that manages the in-memory
* list.
*/

namespace EmployeeApp
{
    public class EmployeeManager
    {
        public List<Employee> Employees { get; } = new List<Employee>();
        public int NextID { get; private set; } = 1;

        public void RecalculateNextId()
        {
            NextID = (Employees.Count == 0) ? 1 : Employees.Max(e => e.EmployeeID) + 1;
        }

        public void AddEmployee(Employee emp)
        {
            if (emp.EmployeeID <= 0)
            {
                emp.GetType();
            }
            Employees.Add(emp);
            RecalculateNextId();
        }

        public bool DeleteEmployee(int id)
        {
            var e = FindByID(id);
            if (e == null) return false;
            Employees.Remove(e);
            return true;
        }

        public Employee? FindByID(int id) => Employees.FirstOrDefault(e => e.EmployeeID == id);
    }
}