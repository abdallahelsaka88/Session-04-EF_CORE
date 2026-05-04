using Session_04_EF_CORE.Models;

namespace Session_04_EF_CORE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AppDbContext context = new AppDbContext();

            #region Add Data

            //var departments = new List<Department>()
            //{
            //    new Department()
            //    {
            //        Name = "IT",
            //        DeptAddress="Cairo",


            //    },

            //    new Department()
            //    {
            //        Name = "HR",
            //        DeptAddress="Giza",


            //    },

            //    new Department()
            //    {
            //        Name = "Sales",
            //        DeptAddress="Tgmoaa",


            //    },

            //    new Department()
            //    {
            //        Name = "Marketing",
            //        DeptAddress="Helwan",
                    
            //    },
            //    new Department()
            //    {
            //        Name = "Marketing",
            //        DeptAddress="Alex",
                    
            //    },

            //};
            //context.Departments.AddRange(departments);


            //var employees = new List<Employee>()
            //{
            //    new Employee()
            //    {
            //        Name = "Abadallah Elsaka",
            //        Age = 22,
            //        EmpAddress = "Alex",

            //        DeptId=1
            //    },
            //    new Employee()
            //    {
            //        Name = "Ali Elsaka",
            //        Age = 28,
            //        EmpAddress = "Alex",

            //        DeptId=2
            //    },
            //    new Employee()
            //    {
            //        Name = "Ahmed Elsaka",
            //        Age = 27,
            //        EmpAddress = "Cairo",
            //        DeptId=3
            //    },
            //    new Employee()
            //    {
            //        Name = "Abadallah Elsaka",
            //        Age = 22,
            //        EmpAddress = "Cairo",

            //        DeptId=4
            //    },new Employee()
            //    {
            //        Name = "Moahamed Elsaka",
            //        Age = 56,
            //        EmpAddress = "Menoufia",

            //        DeptId=5
            //    }
            //};
            //context.Employees.AddRange(employees);
            //context.SaveChanges();
            #endregion






        }
    }
}
