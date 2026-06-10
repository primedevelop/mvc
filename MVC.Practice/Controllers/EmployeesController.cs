using Microsoft.AspNetCore.Mvc;
using MVC.Practice.Interface;
using MVC.Practice.Models;
using System.Threading.Tasks;

namespace MVC.Practice.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly IEmployeesRepository _employeesRepository;

        public EmployeesController(IEmployeesRepository employeesRepository) {
            this._employeesRepository = employeesRepository;
        }

        ////[HttpGet("getList")]
        //public async Task<IActionResult> getList()
        //{
        //    var stringdata = await _employeesRepository.GetEmployeeList();
        //    ViewData["stringdata"] = stringdata;
        //    return View("~/Views/Employees/EmployeeList.cshtml");
        //}

        //public IActionResult getListNormal()
        //{
        //    var stringdata = _employeesRepository.GetEmployeeListNormal();
        //    ViewData["stringdata"] = stringdata;
        //    return View("~/Views/Employees/EmployeeList.cshtml");
        //}

        //public IActionResult AddEmployee(EmployeeModel empObj)
        //{
        //    if (empObj = null)
        //    {
        //        return BadRequest()
        //    }
        //    var stringdata = _employeesRepository.AddEmployee(empObj);

        //    var stateData = _employeesRepository.stateModelList();
        //    TempData[stateData] = stateData;
        //    var datedetails = stateData.Tolist().firstOrDefault();
        //    var stringdata = _employeesRepository.CityModelList(datedetails.id);
        //    TempData[stringdata] = stringdata;

        //    ViewData["GetEmployeeListNormal"] = stringdata;
        //    return View("~/Views/Employees/EmployeeList.cshtml");
        //}

        public IActionResult editEmployee(EmployeeModel empObj)
        {
            if (empObj == null)
            {
                return BadRequest();
            }

            //var stringdata = _employeesRepository.GetEmployee(empObj.id);
            //TempData[stateData] = stringdata;
            //var stateData = _employeesRepository.stateModelList();
            //TempData[stateData] = stateData;
            //var datedetails = stateData.Tolist().firstOrDefault();
            //var stringdata = _employeesRepository.CityModelList(datedetails.id);
            //TempData[stringdata] = stringdata;

            //ViewData["GetEmployeeListNormal"] = stringdata;
            return View("~/Views/Employees/EmployeeList.cshtml");
        }


    }
}
