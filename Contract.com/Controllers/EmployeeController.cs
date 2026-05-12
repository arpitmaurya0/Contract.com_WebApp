using DataAccessLayer.IRepository;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace Contract.com.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IRepos _irepo;

        public EmployeeController(IRepos irepo)
        {
            _irepo = irepo;
        }

        [HttpGet]
        public IActionResult ListAllEmployee()
        {
            var res = _irepo.GetEmployee_Details();
            return View(res);
        }

        [HttpGet]
        public IActionResult AddEmployee()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddEmployee(Employee_Details data)
        {
            if (ModelState.IsValid)
            {
                _irepo.AddEmployee(data);
                return RedirectToAction("ListAllEmployee");
            }
            return View(data);
        }

        [HttpGet]
        public IActionResult UpdateEmployee(int empId)
        {
            var res = _irepo.GetEmployeeByID(empId);
            return View(res);
        }

        [HttpPost]
        public IActionResult UpdateEmployee(Employee_Details data) 
        {
            if (ModelState.IsValid)
            {
                _irepo.UpdateEmployee(data);
                return RedirectToAction("ListAllEmployee");
            }
            return View(data);
        }

        [HttpGet]
        public IActionResult DetailsEmployee(int empId)
        {
            var res = _irepo.GetEmployeeByID(empId);
            return View(res);
        }

        [HttpGet]
        public IActionResult DeleteEmployee(int empId)
        {
            var res = _irepo.GetEmployeeByID(empId);
            return View(res);
        }

        [HttpPost,ActionName("DeleteEmployee")]
        public IActionResult DeleteEmployeeConfirm(int Employee_ID)
        {
            var res = _irepo.DeleteEmployee(Employee_ID);
            if(res == true)
            {
                return RedirectToAction("ListAllEmployee");
            }
            else
            {
                return View();
            }
            
        }
    }
}
