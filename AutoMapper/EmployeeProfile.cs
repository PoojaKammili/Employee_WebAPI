using AutoMapper;
using Employee_Management_API.DTOs;
using Employee_Management_API.Models;


namespace Employee_Management_API.AutoMapper
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile()
        {
            CreateMap<CreateEmployeeDTO, Employee>();
            CreateMap<UpdateEmployeeDTO,Employee>();
            CreateMap<Employee,EmployeeDTO>();
            
        }
    }
}
