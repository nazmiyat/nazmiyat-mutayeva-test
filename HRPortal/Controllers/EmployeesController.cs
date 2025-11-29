using HRPortal.Models;
using HRPortal.Models.DTOModels;
using HRPortal.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HRPortal.Controllers
{
    [Route("api/[controller]/[action]")]
    public class EmployeesController : Controller
    {
        private readonly ILogger<EmployeesController> _logger;

        private readonly IEmployeeService _employeeService;

        private readonly IEmployeeFilterService _employeeFilterService;
        public EmployeesController(ILogger<EmployeesController> logger, IEmployeeService employeeService, IEmployeeFilterService employeeFilterService)
        {
            _logger = logger;
            _employeeService = employeeService;
            _employeeFilterService = employeeFilterService;
        }

        /// <summary>
        /// Get all employees
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            _employeeFilterService.ResetFilter();
            var employees = await _employeeService.GetAllAsync();
            return View(employees);
        }


        /// <summary>
        /// Search employee by procedure from fields FullName,Position,Email or Phone
        /// </summary>
        /// <param name="term"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Search(string term)
        {
            _employeeFilterService.SaveFilter(term, null, null);

            List<EmployeeModel> employeesResult = new List<EmployeeModel>();
            if (!string.IsNullOrWhiteSpace(term))
            {
                employeesResult = (List<EmployeeModel>)await _employeeService.SearchEmployeesAsync(term);

            }
            else
            {
                employeesResult = await _employeeService.GetAllAsync();
            }

            return PartialView("_EmployeesPartial", employeesResult);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);

            return PartialView("_EmployeeActionPartial", employee);
        }

        /// <summary>
        /// Get sorted employee list of existing resource, otherwise no return
        /// </summary>
        /// <param name="sortBy"></param>
        /// <param name="sortDir"></param>
        /// <returns></returns>

        [HttpGet]
        public async Task<IActionResult> Sort(string sortBy, string sortDir)
        {
            //if already filtered data
            var filter = _employeeFilterService.LoadFilter();
            //session
            _employeeFilterService.SaveFilter(filter?.Search, sortBy, sortDir);
            //get data and sort by it

            var employeesResult = await _employeeService.SortEmployeesAsync(filter?.Search, sortBy, sortDir);

            if (employeesResult != null && employeesResult.Count > 0)
            {
                return PartialView("_EmployeesPartial", employeesResult);
            }
            return null;
        }


        /// <summary>
        /// Add or Edit empoyee based on EmployeeID
        /// </summary>
        /// <param name="employee"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddOrEdit([FromBody] EmployeeModel employee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _employeeService.AddOrEditAsync(employee);

            return new JsonResult(null);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        /// <summary>
        /// Remove employee by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            await _employeeService.DeleteAsync(id);

            return new JsonResult(null);
        }
    }
}



