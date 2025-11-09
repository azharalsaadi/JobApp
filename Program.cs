using JobApp.JobApp.Context;
using JobApp.JobApp.Models;
using Microsoft.EntityFrameworkCore;

namespace JobApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
           using JobDbContext _context = new JobDbContext();

            Company comp = new Company();
            comp.CompanyName = "äzhar Store"; 
            _context.companies.Add(comp);
            _context.SaveChanges();

            Console.Write("Enter Employee Name: ");
            string empName = Console.ReadLine();

            Employee employee = new Employee();
            employee.EmployeeName = empName;
            employee.CompanyID = comp.CompanyID;
            _context.employees.Add(employee);
            _context.SaveChanges();

            Console.WriteLine("Employee added successfully to Database ");


        }
    }
}
