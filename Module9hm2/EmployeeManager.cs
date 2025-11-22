using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9hm2
{
    public class EmployeeManager
    {
        private Dictionary<string, string> employees;
        public EmployeeManager()
        {
            employees = new Dictionary<string, string>();
        }
        public bool AddEmployee(string login, string password)
        {
            if (employees.ContainsKey(login))
            {
                Console.WriteLine("Employee with this login already exists!");
                return false;
            }
            employees.Add(login, password);
            Console.WriteLine($"Employee {login} successfully added!");
            return true;
        }

        public bool RemoveEmployee(string login)
        {
            if (!employees.ContainsKey(login))
            {
                Console.WriteLine("Employee with this login does not exist!");
                return false;
            }
            employees.Remove(login);
            Console.WriteLine($"Employee {login} successfully removed!");
            return true;
        }

        public bool UpdateEmployee(string login, string newPassword)
        {
            if (!employees.ContainsKey(login))
            {
                Console.WriteLine("Employee with this login does not exist!");
                return false;
            }
            employees[login] = newPassword;
            Console.WriteLine($"Employee {login} successfully updated!");
            return true;
        }

        public string GetPassword(string login)
        {
            if (employees.TryGetValue(login, out string password))
            {
                return password;
            }

            return null;
        }

        public void DisplayAllEmployees()
        {
            Console.WriteLine("\nEmployee List:");
            foreach (var employee in employees)
            {
                Console.WriteLine($"Login: {employee.Key}, Password: {employee.Value}");
            }
        }
    }
}
