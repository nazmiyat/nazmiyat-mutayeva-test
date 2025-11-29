using HRPortal.Models.DTOModels;

namespace HRPortal.Services
{
    public interface IEmployeeService
    {
        public Task<List<EmployeeModel>> GetAllAsync();

        public Task<EmployeeModel> GetByIdAsync(int id);

        public Task<EmployeeModel> GetByAsync(string term);

        Task<IList<EmployeeModel>> SearchEmployeesAsync(string term);

        Task<List<EmployeeModel>> AddOrEditAsync(EmployeeModel employeeModel);

        Task<List<EmployeeModel>> DeleteAsync(int id);

        Task<IList<EmployeeModel>> SortEmployeesAsync(string term, string sortBy, string sortDir);



    }
}
