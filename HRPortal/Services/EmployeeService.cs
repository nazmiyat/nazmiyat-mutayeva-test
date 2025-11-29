using AutoMapper;
using HRPortal.Models.DTOModels;
using HRPortal.Models.ViewModels;
using HRPortal.Repositories;

namespace HRPortal.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;


        private readonly ILogger<EmployeeService> _logger;

        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepository employeeRepository, ILogger<EmployeeService> logger, IMapper mapper)
        {
            _employeeRepository = employeeRepository;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<List<EmployeeModel>> GetAllAsync()
        {
            try
            {
                var employees = await _employeeRepository.GetAllEmployeesAsync();
                List<EmployeeModel> employeeModel = _mapper.Map<List<EmployeeModel>>(employees);
                return employeeModel;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IList<EmployeeModel>> SearchEmployeesAsync(string term)
        {
            try
            {
                var employees = await _employeeRepository.SearchEmployeesAsync(term);
                List<EmployeeModel> employeesModel = _mapper.Map<List<EmployeeModel>>(employees);
                return employeesModel;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<EmployeeModel>> AddOrEditAsync(EmployeeModel employeeModel)
        {
            try
            {
                var employee = _mapper.Map<Employee>(employeeModel);

                if (employee != null && employee.EmployeeID != 0)
                {
                    await _employeeRepository.UpdateEmployeeAsync(employee);
                }
                else
                {
                    await _employeeRepository.AddEmployeeAsync(employee);
                }
            }
            catch (Exception ex)
            {
                throw ex;

            }

            return await GetAllAsync();
        }

        public async Task<List<EmployeeModel>> DeleteAsync(int id)
        {
            try
            {

                if (id != 0)
                {
                    await _employeeRepository.DeleteEmployeeAsync(id);
                }
            }
            catch (Exception ex)
            {
                throw ex;

            }

            return await GetAllAsync();
        }

        Task<EmployeeModel> IEmployeeService.GetByAsync(string term)
        {
            throw new NotImplementedException();
        }

        async Task<EmployeeModel> IEmployeeService.GetByIdAsync(int id)
        {
            try
            {

                var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
                EmployeeModel employeeModel = _mapper.Map<EmployeeModel>(employee);

                return employeeModel;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IList<EmployeeModel>> SortEmployeesAsync(string term, string sortBy, string sortDir)
        {
            IList<EmployeeModel> employees = new List<EmployeeModel>();

            if (!string.IsNullOrWhiteSpace(sortBy) && !string.IsNullOrWhiteSpace(sortDir))
            {
                //get already filtered data if exist 
                if (!string.IsNullOrWhiteSpace(term))
                {
                    employees = await SearchEmployeesAsync(term);
                }
                else
                {
                    employees = await GetAllAsync();
                }
                var propertyInfo = typeof(EmployeeModel).GetProperty(sortBy);
                return sortDir == "Asc"
                    ? employees.OrderBy(x => propertyInfo.GetValue(x, null)).ToList()
                    : employees.OrderByDescending(x => propertyInfo.GetValue(x, null)).ToList();
            }

            return null;
        }
    }
}
