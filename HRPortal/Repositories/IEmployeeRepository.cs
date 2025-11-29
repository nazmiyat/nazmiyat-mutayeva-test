using HRPortal.Models;
using HRPortal.Models.DTOModels;
using HRPortal.Models.ViewModels;

namespace HRPortal.Repositories
{
    public interface IEmployeeRepository
    {
        Task<IList<Employee>> GetAllEmployeesAsync();
        Task<IList<Employee>> SearchEmployeesAsync(string term);
        Task<Employee> GetEmployeeByIdAsync(int id);
        Task AddEmployeeAsync(Employee employee);
        Task UpdateEmployeeAsync(Employee employee);
        Task DeleteEmployeeAsync(int id);
        List<EmployeeExportView> GetEmployeeExportViews(EmployeeFilter employeeFilter);
    }
}
