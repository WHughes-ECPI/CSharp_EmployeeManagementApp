/*******************************************************************
* Name: Will Hughes
* Date: 11/1/2025
* Assignment: SDC320 Week 4 Project
*
*
* This is the repository that provides SQLite CRUD operations for 
* the Employee model. On first run it will create the database 
* file and Employee table if they do not exist.
*/

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;

namespace EmployeeApp
{
    public class EmployeeRepository
    {
        private readonly string _dbPath;
        private string ConnStr => $"Data Source={_dbPath};Version=3;";

        public EmployeeRepository(string dbPath = "employee.db")
        {
            _dbPath = dbPath;
            Initialize();
        }

        private void Initialize()
        {
            using var conn = new SQLiteConnection(ConnStr);
            conn.Open();

            using var cmd = new SQLiteCommand(@"
                CREATE TABLE IF NOT EXISTS Employees (
                    EmployeeID     INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName      TEXT NOT NULL,
                    LastName       TEXT NOT NULL,
                    Department     TEXT NOT NULL,
                    Address        TEXT NOT NULL,
                    City           TEXT NOT NULL,
                    State          TEXT NOT NULL,
                    Phone          TEXT NOT NULL,
                    Email          TEXT NOT NULL,
                    EmpType        TEXT NOT NULL CHECK (EmpType IN ('Salaried','Hourly','Commission')),
                    AnnualSalary   REAL NULL,
                    HourlyRate     REAL NULL,
                    HoursWorked    REAL NULL,
                    BasePay        REAL NULL,
                    CommissionRate REAL NULL,
                    SalesTotal     REAL NULL
                );
            ", conn);

            cmd.ExecuteNonQuery();
        }

        // ---------------------------
        // API expected by Program.cs
        // ---------------------------

        // Returns the next id (for display). Real inserts still use AUTOINCREMENT.
        public int NextID()
        {
            using var conn = new SQLiteConnection(ConnStr);
            conn.Open();
            using var cmd = new SQLiteCommand("SELECT IFNULL(MAX(EmployeeID), 0) + 1 FROM Employees;", conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // Add and return the new EmployeeID
        public int AddEmployee(Employee e)
        {
            return Add(e);
        }

        // Property used by Program.cs to enumerate current employees
        public List<Employee> Employees => GetAll();

        public Employee? FindByID(int id) => GetById(id);

        public bool DeleteEmployee(int id) => Delete(id);

        // ---------------------------
        // Core CRUD (internal usage)
        // ---------------------------

        private int Add(Employee e)
        {
            using var conn = new SQLiteConnection(ConnStr);
            conn.Open();

            using var cmd = new SQLiteCommand(@"
                INSERT INTO Employees
                    (FirstName, LastName, Department, Address, City, State, Phone, Email,
                     EmpType, AnnualSalary, HourlyRate, HoursWorked, BasePay, CommissionRate, SalesTotal)
                VALUES
                    (@first, @last, @dept, @addr, @city, @state, @phone, @email,
                     @type, @annual, @hrate, @hours, @base, @crate, @sales);
                SELECT last_insert_rowid();
            ", conn);

            // Map common fields
            cmd.Parameters.AddWithValue("@first", e.FirstName);
            cmd.Parameters.AddWithValue("@last", e.LastName);
            cmd.Parameters.AddWithValue("@dept", e.Department);
            cmd.Parameters.AddWithValue("@addr", e.Contact.Address);
            cmd.Parameters.AddWithValue("@city", e.Contact.City);
            cmd.Parameters.AddWithValue("@state", e.Contact.State);
            cmd.Parameters.AddWithValue("@phone", e.Contact.Phone);
            cmd.Parameters.AddWithValue("@email", e.Contact.Email);

            // Determine employee type (FIX: ensure 'type' exists and is in scope)
            string empType = e switch
            {
                SalariedEmployee => "Salaried",
                HourlyEmployee => "Hourly",
                CommissionEmployee => "Commission",
                _ => throw new InvalidOperationException("Unknown employee type.")
            };
            cmd.Parameters.AddWithValue("@type", empType);

            // Nullables by type
            decimal? annual = null, hrate = null, basePay = null, cRate = null, sales = null;
            double? hours = null;

            switch (e)
            {
                case SalariedEmployee se:
                    annual = se.AnnualSalary;
                    break;

                case HourlyEmployee he:
                    hrate = he.HourlyRate;
                    hours = he.HoursWorked;
                    break;

                case CommissionEmployee ce:
                    // IMPORTANT: your constructor ordering is (basePay, commissionRate, salesTotal)
                    basePay = ce.BasePay;
                    cRate = ce.CommissionRate;
                    sales = ce.SalesTotal;
                    break;
            }

            cmd.Parameters.AddWithValue("@annual", (object?)annual ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@hrate", (object?)hrate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@hours", (object?)hours ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@base", (object?)basePay ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@crate", (object?)cRate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@sales", (object?)sales ?? DBNull.Value);

            var id = Convert.ToInt32(cmd.ExecuteScalar());
            return id;
        }

        private bool Update(Employee e)
        {
            using var conn = new SQLiteConnection(ConnStr);
            conn.Open();

            using var cmd = new SQLiteCommand(@"
                UPDATE Employees SET
                    FirstName=@first, LastName=@last, Department=@dept,
                    Address=@addr, City=@city, State=@state, Phone=@phone, Email=@email,
                    EmpType=@type,
                    AnnualSalary=@annual, HourlyRate=@hrate, HoursWorked=@hours,
                    BasePay=@base, CommissionRate=@crate, SalesTotal=@sales
                WHERE EmployeeID=@id;
            ", conn);

            cmd.Parameters.AddWithValue("@id", e.EmployeeID);
            cmd.Parameters.AddWithValue("@first", e.FirstName);
            cmd.Parameters.AddWithValue("@last", e.LastName);
            cmd.Parameters.AddWithValue("@dept", e.Department);
            cmd.Parameters.AddWithValue("@addr", e.Contact.Address);
            cmd.Parameters.AddWithValue("@city", e.Contact.City);
            cmd.Parameters.AddWithValue("@state", e.Contact.State);
            cmd.Parameters.AddWithValue("@phone", e.Contact.Phone);
            cmd.Parameters.AddWithValue("@email", e.Contact.Email);

            string empType = e switch
            {
                SalariedEmployee => "Salaried",
                HourlyEmployee => "Hourly",
                CommissionEmployee => "Commission",
                _ => throw new InvalidOperationException("Unknown employee type.")
            };
            cmd.Parameters.AddWithValue("@type", empType);

            decimal? annual = null, hrate = null, basePay = null, cRate = null, sales = null;
            double? hours = null;

            switch (e)
            {
                case SalariedEmployee se:
                    annual = se.AnnualSalary;
                    break;

                case HourlyEmployee he:
                    hrate = he.HourlyRate;
                    hours = he.HoursWorked;
                    break;

                case CommissionEmployee ce:
                    basePay = ce.BasePay;
                    cRate = ce.CommissionRate;
                    sales = ce.SalesTotal;
                    break;
            }

            cmd.Parameters.AddWithValue("@annual", (object?)annual ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@hrate", (object?)hrate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@hours", (object?)hours ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@base", (object?)basePay ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@crate", (object?)cRate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@sales", (object?)sales ?? DBNull.Value);

            return cmd.ExecuteNonQuery() == 1;
        }

        private bool Delete(int id)
        {
            using var conn = new SQLiteConnection(ConnStr);
            conn.Open();
            using var cmd = new SQLiteCommand("DELETE FROM Employees WHERE EmployeeID=@id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() == 1;
        }

        private Employee? GetById(int id)
        {
            using var conn = new SQLiteConnection(ConnStr);
            conn.Open();
            using var cmd = new SQLiteCommand("SELECT * FROM Employees WHERE EmployeeID=@id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return Map(r);
        }

        private List<Employee> GetAll()
        {
            using var conn = new SQLiteConnection(ConnStr);
            conn.Open();
            using var cmd = new SQLiteCommand("SELECT * FROM Employees ORDER BY EmployeeID;", conn);
            using var r = cmd.ExecuteReader();

            var list = new List<Employee>();
            while (r.Read()) list.Add(Map(r));
            return list;
        }

        private static Employee Map(SQLiteDataReader r)
        {
            int id = r.GetInt32(r.GetOrdinal("EmployeeID"));
            string first = r.GetString(r.GetOrdinal("FirstName"));
            string last = r.GetString(r.GetOrdinal("LastName"));
            string dept = r.GetString(r.GetOrdinal("Department"));

            var contact = new ContactInfo(
                r.GetString(r.GetOrdinal("Address")),
                r.GetString(r.GetOrdinal("City")),
                r.GetString(r.GetOrdinal("State")),
                r.GetString(r.GetOrdinal("Phone")),
                r.GetString(r.GetOrdinal("Email"))
            );

            string type = r.GetString(r.GetOrdinal("EmpType"));

            return type switch
            {
                "Salaried" => new SalariedEmployee(
                    id, first, last, dept, contact,
                    SafeGetDecimal(r, "AnnualSalary", 0m)
                ),
                "Hourly" => new HourlyEmployee(
                    id, first, last, dept, contact,
                    SafeGetDecimal(r, "HourlyRate", 0m),
                    SafeGetDouble(r, "HoursWorked", 0.0)
                ),
                "Commission" => new CommissionEmployee(
                    id, first, last, dept, contact,
                    SafeGetDecimal(r, "BasePay", 0m),
                    SafeGetDecimal(r, "CommissionRate", 0m),
                    SafeGetDecimal(r, "SalesTotal", 0m)
                ),
                _ => throw new InvalidOperationException($"Unknown EmpType: {type}")
            };
        }

        private static decimal SafeGetDecimal(SQLiteDataReader r, string col, decimal dflt)
            => r[col] is DBNull ? dflt : Convert.ToDecimal(r[col]);

        private static double SafeGetDouble(SQLiteDataReader r, string col, double dflt)
            => r[col] is DBNull ? dflt : Convert.ToDouble(r[col]);

        // ---------------------------
        // Public helpers if you later
        // want to call Update() explicitly
        // ---------------------------
        public bool Save(Employee e)
        {
            if (e.EmployeeID <= 0)
            {
                Add(e);
                return true;
            }
            return Update(e);
        }
    }
}