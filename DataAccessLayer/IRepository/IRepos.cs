using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.IRepository
{
    public interface IRepos
    {
        public bool ValidateUser(string uEmail, string uPassword);
        public bool RegiserUser(User_Details user);

        public User_Details GetUser(string uEmail);
        public bool UpdateUser(User_Details user);
        public bool AddEmployee(Employee_Details employee);

        public List<Employee_Details> GetEmployee_Details();

        public bool UpdateEmployee(Employee_Details employee);
        public bool DeleteEmployee(int employeeId);
        public Employee_Details GetEmployeeByID(int employeeId);
    }
}
