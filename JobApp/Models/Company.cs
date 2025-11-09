using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobApp.JobApp.Models
{
    internal class Company
    {
        [key]
        public int CompanyID { get; set; }
        public string CompanyName { get; set; }

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();

        

    }
}
