using HRPortal.Models.DTOModels;
using AutoMapper;
using HRPortal.Models.ViewModels;

namespace HRPortal.Mappings
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile()
        {
            CreateMap<Employee, EmployeeModel>();
            CreateMap<EmployeeModel, Employee>();
            //CreateMap<EmployeeModel, Employee>()
            //    .ForMember(u => u.EmployeeID, options => options.MapFrom(input => input.EmployeeID))
            //    .ForMember(u => u.FullName, options => options.MapFrom(input => input.FullName))
            //    .ForMember(u => u.Position, options => options.MapFrom(input => input.Position))
            //    .ForMember(u => u.Department, options => options.MapFrom(input => input.Department))
            //    .ForMember(u => u.HireDate, options => options.MapFrom(input => input.HireDate))
            //    .ForMember(u => u.FilePath, options => options.MapFrom(input => input.FilePath))
            //    .ForMember(u => u.FileBlob, options => options.MapFrom(input => input.FileBlob))
            //    .ForMember(u => u.CreatedAt, options => options.MapFrom(input => input.CreatedAt))
            //    .ForMember(u => u.Email, options => options.MapFrom(input => input.Email))
            //    .ForMember(u => u.Phone, options => options.MapFrom(input => input.Phone))
            //    .ForMember(u => u.Salary, options => options.MapFrom(input => input.Salary));
        }
    }
}
