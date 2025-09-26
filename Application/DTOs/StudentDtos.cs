namespace AcademicRegistry.Application.DTOs;

public record CreateStudentRequest(string Name, string Email, List<int> SubjectIds);
public record UpdateStudentRequest(string Name, string Email, List<int> SubjectIds);

public record StudentDto(int Id, string Name, string Email);

public record StudentSubjectDto(int SubjectId, string SubjectName, string ProfessorName);

public record StudentDetailDto(int Id, string Name, string Email, List<StudentSubjectDto> Subjects, Dictionary<int, List<string>> ClassmatesPorMateria) : StudentDto(Id, Name, Email);

public record SubjectDto(int Id, string Name, int Credits, int ProfessorId, string ProfessorName);

public record ProfessorDto(int Id, string Name, int SubjectCount);

public record SimpleStudentDto(int Id, string Name);
public record ClassmatesPerSubjectDto(int SubjectId, string SubjectName, List<SimpleStudentDto> Classmates);
public record ClassmatesResponseDto(int StudentId, List<ClassmatesPerSubjectDto> Subjects);
