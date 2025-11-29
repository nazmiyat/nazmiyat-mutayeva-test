using AutoMapper;
using HRPortal.Models.ViewModels;

namespace HRPortal.Models.DTOModels
{
    [AutoMap(typeof(Employee))]
    public class EmployeeModel
    {
        public int EmployeeID { get; set; }

        public string FullName { get; set; }

        public string Position { get; set; }
        public string Department { get; set; }
        public DateOnly HireDate { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public decimal? Salary { get; set; }
        public byte[]? FileBlob { get; set; }
        public string? FilePath { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
