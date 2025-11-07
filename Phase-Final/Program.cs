/*******************************************************************
* Name: Will Hughes
* Date: 11/1/2025
* Assignment: SDC320 Week 5 Project - Final Phase
*
* This is the Main Application file.
*/

namespace EmployeeApp
{
    internal class Program
    {
        // Initialize Employee Repository
        private static EmployeeRepository _manager = new EmployeeRepository();

        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Will Hughes - Week 5 Project - Employee Management System\n");

            bool exit = false;
            while (!exit)
            {
                ShowMenu();
                Console.Write("Select an option: ");
                var input = Console.ReadLine()?.Trim();
                Console.WriteLine();
                switch (input)
                {
                    case "1": CreateEmployee(); break;
                    case "2": ListEmployees(); break;
                    case "3": UpdateEmployee(); break;
                    case "4": DeleteEmployee(); break;
                    case "5": ShowPayroll(); break; //polymorphism
                    case "0": exit = true; break;
                    default: Console.WriteLine("Invalid option. Please try again.\n"); break;
                }
            }

            Console.WriteLine("Exiting Employee Management System. Goodbye!");
        }

        private static void ShowMenu()
        {
            Console.WriteLine("Employee Management System Menu:");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. List Employees");
            Console.WriteLine("3. Update Employee");
            Console.WriteLine("4. Delete Employee");
            Console.WriteLine("5. Show Payroll");
            Console.WriteLine("0. Exit");
        }

        private static void CreateEmployee()
        {
            Console.WriteLine("Choose Employee Type to Add:");
            Console.WriteLine("1. Salaried Employee");
            Console.WriteLine("2. Hourly Employee");
            Console.WriteLine("3. Commission Employee");
            Console.Write("Select an option: ");

            var t = Console.ReadLine()?.Trim();
            if (t != "1" && t != "2" && t != "3")
            {
                Console.WriteLine("Invalid employee type selected.\n");
                return;
            }

            Console.Write("First Name: ");
            var first = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.Write("Last Name: ");
            var last = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.Write("Department: ");
            var department = Console.ReadLine()?.Trim() ?? string.Empty;

            //Contact composition
            Console.Write("Address: ");
            var address = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.Write("City: ");
            var city = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.Write("State: ");
            var state = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.Write("Phone: ");
            var phone = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.Write("Email: ");
            var email = Console.ReadLine()?.Trim() ?? string.Empty;
            var contact = new ContactInfo(address, city, state, phone, email);

            Employee newEmp;
            if (t == "1")
            {
                Console.Write("Annual Salary: ");
                var salary = decimal.Parse(Console.ReadLine() ?? "0");
                newEmp = new SalariedEmployee(0, first, last, department, contact, salary);

                
            }
            else if (t == "2")
            {
                Console.Write("Hourly Rate: ");
                var rate = decimal.Parse(Console.ReadLine() ?? "0");
                Console.Write("Hours Worked: ");
                var hours = double.Parse(Console.ReadLine() ?? "0");
                newEmp = new HourlyEmployee(0, first, last, department, contact, rate, hours);
                
            }
            else if (t == "3")
            {
                Console.Write("Base Salary: ");
                var baseSalary = decimal.Parse(Console.ReadLine() ?? "0");
                Console.Write("Sales Amount: ");
                var sales = decimal.Parse(Console.ReadLine() ?? "0");
                Console.Write("Commission Rate (as decimal): ");
                var rate = decimal.Parse(Console.ReadLine() ?? "0");
                newEmp = new CommissionEmployee(0, first, last, department, contact, baseSalary, sales, rate);
                
            }
            else
            {
                return;
            }

            int newID = _manager.AddEmployee(newEmp);
            Console.WriteLine("Employee added successfully.\n");
        }

        private static void ListEmployees()
        {
            if (_manager.Employees.Count == 0)
            {
                Console.WriteLine("No employees to display.\n");
                return;
            }

            Console.WriteLine("Employee List:");
            Console.WriteLine("ID  | Type                 | Name                    | Department     |        Pay | Contact Info");
            Console.WriteLine(new string('-', 120));
            foreach (var emp in _manager.Employees)
            {
                Console.WriteLine(emp.ToDisplayRow());
            }
            Console.WriteLine();
        }

        private static void UpdateEmployee()
        {
            Console.Write("Enter Employee ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.\n");
                return;
            }

            var emp = _manager.FindByID(id);
            if (emp == null)
            {
                Console.WriteLine("Employee not found.\n");
                return;
            }

            Console.Write("First Name (leave blank to keep current): ");
            var first = Console.ReadLine()?.Trim();
            Console.Write("Last Name (leave blank to keep current): ");
            var last = Console.ReadLine()?.Trim();
            Console.Write("Department (leave blank to keep current): ");
            var department = Console.ReadLine()?.Trim();

            //Contact composition
            Console.Write("Address (leave blank to keep current): ");
            var address = Console.ReadLine()?.Trim();
            Console.Write("City (leave blank to keep current): ");
            var city = Console.ReadLine()?.Trim();
            Console.Write("State (leave blank to keep current): ");
            var state = Console.ReadLine()?.Trim();
            Console.Write("Phone (leave blank to keep current): ");
            var phone = Console.ReadLine()?.Trim();
            Console.Write("Email (leave blank to keep current): ");
            var email = Console.ReadLine()?.Trim();
            var contact = new ContactInfo(
                string.IsNullOrWhiteSpace(address) ? emp.Contact.Address : address,
                string.IsNullOrWhiteSpace(city) ? emp.Contact.City : city,
                string.IsNullOrWhiteSpace(state) ? emp.Contact.State : state,
                string.IsNullOrWhiteSpace(phone) ? emp.Contact.Phone : phone,
                string.IsNullOrWhiteSpace(email) ? emp.Contact.Email : email
            );

            emp.UpdateIdentity(
                    string.IsNullOrWhiteSpace(first) ? emp.FirstName : first!,
                    string.IsNullOrWhiteSpace(last) ? emp.LastName : last!,
                    string.IsNullOrWhiteSpace(department) ? emp.Department : department!,
                    contact
                    );
            Console.WriteLine("Employee updated successfully.\n");

            switch (emp)
            {
                case SalariedEmployee se:
                    Console.Write("Annual Salary (leave blank to keep current): ");
                    var salaryInput = Console.ReadLine()?.Trim();
                    if (decimal.TryParse(salaryInput, out decimal salary))
                    {
                        se.AnnualSalary = salary;
                    }
                    break;
                case HourlyEmployee he:
                    Console.Write("Hourly Rate (leave blank to keep current): ");
                    var rateInput = Console.ReadLine()?.Trim();
                    if (decimal.TryParse(rateInput, out decimal rate))
                    {
                        he.HourlyRate = rate;
                    }
                    Console.Write("Hours Worked (leave blank to keep current): ");
                    var hoursInput = Console.ReadLine()?.Trim();
                    if (double.TryParse(hoursInput, out double hours))
                    {
                        he.HoursWorked = hours;
                    }
                    break;
                case CommissionEmployee ce:
                    Console.Write("Base Salary (leave blank to keep current): ");
                    var baseInput = Console.ReadLine()?.Trim();
                    if (decimal.TryParse(baseInput, out decimal baseSalary))
                    {
                        ce.BasePay = baseSalary;
                    }
                    Console.Write("Sales Amount (leave blank to keep current): ");
                    var salesInput = Console.ReadLine()?.Trim();
                    if (decimal.TryParse(salesInput, out decimal sales))
                    {
                        ce.SalesTotal = sales;
                    }
                    Console.Write("Commission Rate (as decimal, leave blank to keep current): ");
                    var commInput = Console.ReadLine()?.Trim();
                    if (decimal.TryParse(commInput, out decimal commRate))
                    {
                        ce.CommissionRate = commRate;
                    }
                    break;


            }
            // Persist changes to the database
            if (_manager.Save(emp))
            {
                Console.WriteLine("Employee compensation details saved.\n");
            }
            else
            {
                Console.WriteLine("Nothing was saved (no matching record?).\n");
            }

            Console.WriteLine("Employee compensation details updated successfully.\n");
        }

            private static void DeleteEmployee()
            {
                Console.Write("Enter Employee ID to delete: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Invalid ID.\n");
                    return;
                }

                if (_manager.DeleteEmployee(id))
                {
                    Console.WriteLine("Employee deleted successfully.\n");
                }
                else
                {
                    Console.WriteLine("Employee not found.\n");
                }
            }

            private static void ShowPayroll()
            {
                if (_manager.Employees.Count == 0)
                {
                    Console.WriteLine("No employees to display.\n");
                    return;
                }

                Console.WriteLine("Payroll Information:");
                Console.WriteLine("ID  | Type                 | Name                    | Department     |        Pay | Contact Info");
                Console.WriteLine(new string('-', 120));

                foreach (var emp in _manager.Employees)
                {
                    Console.WriteLine(emp.ToDisplayRow());
                }
                Console.WriteLine();
            }
    
      private static decimal ClampCommissionRate(decimal rate)
        {
            if (rate < 0m) return 0m;
            if (rate > 1m) return 1m;
            return rate;
        }  
    }
}