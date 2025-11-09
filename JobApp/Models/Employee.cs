using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobApp.JobApp.Models
{
    internal class Employee
    {
        [key]
        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; }

        //
        [ForeignKey(nameof(Company))]
        public int CompanyID { get; set; }
        public Company Company { get; set; }

    }
}
