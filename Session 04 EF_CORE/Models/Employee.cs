using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_04_EF_CORE.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Age { get; set; }
        public DateTime BirthDate { get; set; }

        public string EmpAddress { get; set; }
        public Address Address { get; set; }
        public int DeptId { get; set; } // Foreign Key

        public Department WorkFor { get; set; }

    }
}
