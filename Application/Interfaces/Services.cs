using AcademicRegistry.Application.DTOs;

namespace AcademicRegistry.Application.Interfaces;

public interface IStudentService
{
    Task<List<StudentDetailDto>> GetAllAsync();
    Task<StudentDetailDto?> GetByIdAsync(int id);
    Task<StudentDetailDto> CreateAsync(CreateStudentRequest req);
    Task UpdateAsync(int id, UpdateStudentRequest req);
    Task DeleteAsync(int id);
    Task<ClassmatesResponseDto> GetClassmatesAsync(int id);
}

public interface ISubjectService
{
    Task<List<SubjectDto>> GetAllAsync();
    Task<SubjectDto?> GetByIdAsync(int id);
}

public interface IProfessorService
{
    Task<List<ProfessorDto>> GetAllAsync();
    Task<ProfessorDto?> GetByIdAsync(int id);
}
