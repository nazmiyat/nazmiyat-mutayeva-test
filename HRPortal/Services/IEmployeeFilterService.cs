using HRPortal.Models;

namespace HRPortal.Services
{
    public interface IEmployeeFilterService
    {
        public void SaveFilter(string term, string sortBy, string sortDir);

        public EmployeeFilter? LoadFilter();

        public void ResetFilter();

        public string Exist(string term, string sortBy, string sortDir);
       
    }
}
