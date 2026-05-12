using DataAccessLayer.IRepository;
using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.BusinessLayer
{
    public class Repository : IRepos
    {
        public readonly CETContext _db;
        public Repository (CETContext db){
            _db = db; 
        }

        public bool ValidateUser(string uEmail, string uPassword)
        {
            var user = _db.UserDetails.FirstOrDefault(x=>x.User_EmailId == uEmail && x.User_Password == uPassword);
            return true;
        }

        public bool RegiserUser(User_Details user)
        {
            _db.UserDetails.Add(user);
            _db.SaveChanges();
            return true;
        }

        public User_Details GetUser(string uEmail)
        {
            var user = _db.UserDetails.FirstOrDefault(x=>x.User_EmailId==uEmail);
            return user;
        }

        public bool UpdateUser(User_Details user)
        {
            _db.UserDetails.Update(user);
            _db.SaveChanges();
            return true;
        }

        public bool AddEmployee(Employee_Details employee)
        {
            _db.EmployeeDetails.Add(employee);
            _db.SaveChanges();
            return true;
        }

        public List<Employee_Details> GetEmployee_Details()
        {
            var res = _db.EmployeeDetails.ToList();
            return res;
        }

        public bool UpdateEmployee(Employee_Details employee)
        {
            _db.EmployeeDetails.Update(employee);
            _db.SaveChanges();
            return true;
        }

        public bool DeleteEmployee(int employeeId)
        {
            var emp = _db.EmployeeDetails.Find(employeeId);
            if(emp == null)
            {
                return false;
            }
            _db.EmployeeDetails.Remove(emp);
            _db.SaveChanges();
            return true;
        }

        public Employee_Details GetEmployeeByID(int employeeId)
        {
            return _db.EmployeeDetails.FirstOrDefault(x => x.Employee_ID == employeeId);
        }
    }
}
