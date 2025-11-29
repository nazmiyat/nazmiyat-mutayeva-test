using DocumentFormat.OpenXml.Bibliography;
using HRPortal.Data;
using HRPortal.Models;
using HRPortal.Models.DTOModels;
using HRPortal.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Xml;

namespace HRPortal.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly HRPortalDbContext _context;

        public EmployeeRepository(HRPortalDbContext context)
        {
            _context = context;
        }

        public async Task AddEmployeeAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            var entityToDelete = await _context.Employees.FirstOrDefaultAsync(e => e.EmployeeID == id);
            if (entityToDelete != null)
            {
                _context.Employees.Remove(entityToDelete);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IList<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees.FirstOrDefaultAsync(e => e.EmployeeID == id);
        }

        public async Task<IList<Employee>> SearchEmployeesAsync(string term)
        {
            var employees = await _context.Employees.FromSqlRaw("EXEC sp_SearchEmployees @SearchText={0}", term).ToListAsync();

            return employees;
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            _context.Update(employee);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Get employees from view , filter data if needed.
        /// </summary>
        /// <param name="employeeFilter"></param>
        /// <returns></returns>
        public List<EmployeeExportView> GetEmployeeExportViews(EmployeeFilter employeeFilter)
        {
            List<EmployeeExportView> data = _context.EmployeeExportViews.ToList();

            if (data != null && employeeFilter != null && !string.IsNullOrWhiteSpace(employeeFilter.Search))
            {
                data = data.Where(x => x.FullName.Contains(employeeFilter.Search)
                || x.Department.Contains(employeeFilter.Search)
                || x.Position.Contains(employeeFilter.Search)
                || x.Email.Contains(employeeFilter.Search)
                || x.Phone.Contains(employeeFilter.Search)
                )
                .ToList();
            }

            return data;
        }
    }
}
