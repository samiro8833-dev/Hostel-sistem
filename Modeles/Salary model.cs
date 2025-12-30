using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hostel_sistem.Modeles
{
    internal class Salary_model
    {
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string Position { get; set; }
        public string Month { get; set; }

        public decimal BasicSalary { get; set; }

        public string PaymentDate { get; set; }
    }
}
