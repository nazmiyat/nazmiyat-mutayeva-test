namespace HRPortal.Models.ViewModels
{
    public class Employee
    {
        public required int EmployeeID { get; set; }

        public required string FullName { get; set; }

        public required string Position { get; set; }
        public required string Department { get; set; }
        public required DateOnly HireDate { get; set; }
        public  string? Email { get; set; }
        public string? Phone { get; set; }
        public decimal? Salary { get; set; }
        public byte[]? FileBlob { get; set; }
        public string? FilePath { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
