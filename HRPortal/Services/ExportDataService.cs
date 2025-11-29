using HRPortal.Models.DTOModels;
using HRPortal.Repositories;

namespace HRPortal.Services
{
    public class ExportDataService : IExportDataService
    {
        private readonly IEmployeeFilterService _employeeFilterService;

        private readonly IEmployeeRepository _employeeRepository;
        public ExportDataService(IEmployeeFilterService employeeFilterService, IEmployeeRepository employeeRepository) { 
            _employeeFilterService = employeeFilterService;
            _employeeRepository = employeeRepository;
        
        }
        public List<EmployeeExportView> GetCurrentData()
        {
            var filter = _employeeFilterService.LoadFilter();

            var employees=_employeeRepository.GetEmployeeExportViews(filter);

            return employees;
        }
    }
}
