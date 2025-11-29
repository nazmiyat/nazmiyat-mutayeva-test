namespace HRPortal.Models.DTOModels
{
    public class EmployeeExportView
    {
        public int EmployeeID { get; set; }

        public string FullName { get; set; }

        public string Position { get; set; }
        public string Department { get; set; }
        public DateOnly HireDate { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public decimal? Salary { get; set; }
    }
}
