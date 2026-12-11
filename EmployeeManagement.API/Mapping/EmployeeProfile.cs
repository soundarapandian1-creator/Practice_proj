using AutoMapper;
using EmployeeManagement.Business.DTOs;
using EmployeeManagement.Data.Models;

namespace EmployeeManagement.API.Mapping
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile()
        {
            CreateMap<CreateEmployeeDto, Employee>();
            CreateMap<UpdateEmployeeDto, Employee>();
            CreateMap<Employee, EmployeeDto>();
        }
    }
}   