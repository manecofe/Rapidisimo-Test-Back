using AcademicRegistry.Application.DTOs;
using AcademicRegistry.Domain.Entities;
using AutoMapper;

namespace AcademicRegistry.Application.Mapping;

public class StudentProfile : Profile
{
    public StudentProfile()
    {
        CreateMap<Student, StudentDto>();
    }
}
