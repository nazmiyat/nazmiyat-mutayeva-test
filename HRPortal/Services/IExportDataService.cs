using HRPortal.Models.DTOModels;

namespace HRPortal.Services
{
    public interface IExportDataService
    {
        List<EmployeeExportView> GetCurrentData();
    }
}
