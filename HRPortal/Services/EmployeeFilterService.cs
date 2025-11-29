using HRPortal.Extensions;
using HRPortal.Models;

namespace HRPortal.Services
{
    public class EmployeeFilterService : IEmployeeFilterService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EmployeeFilterService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session => _httpContextAccessor.HttpContext!.Session;

        public void SaveFilter(string term, string sortBy, string sortDir)
        {
            EmployeeFilter filter = new EmployeeFilter
            {
                Search = term,
                SortBy = sortBy,
                SortDir = sortDir
            };
            Session.SetObject("FilterData", filter);
        }

        public EmployeeFilter? LoadFilter()
        {
            return Session.GetObject<EmployeeFilter>("FilterData");
        }

        public void ResetFilter()
        {
            Session.SetObject("FilterData", new EmployeeFilter());
        }



        public string Exist(string term, string sortBy, string sortDir)
        {
            return null;
        }
    }
}
