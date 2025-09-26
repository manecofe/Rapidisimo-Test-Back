using AcademicRegistry.Application.DTOs;
using AcademicRegistry.Application.Interfaces;
using AcademicRegistry.Domain.Entities;
using AcademicRegistry.Domain.Exceptions;
using AcademicRegistry.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademicRegistry.Application.Services;

public class StudentService : IStudentService
{
    private readonly AcademicDbContext _db;

    public StudentService(AcademicDbContext db)
    {
        _db = db;
    }

    public async Task<StudentDetailDto> CreateAsync(CreateStudentRequest req)
    {
        ValidateSubjectsLength(req.SubjectIds);
        var subjects = await _db.Subjects.Include(s=>s.Professor).Where(s => req.SubjectIds.Contains(s.Id)).ToListAsync();
        if (subjects.Count != 3)
            throw new ValidationException("Debe seleccionar exactamente 3 materias existentes.");
        var distinctProfessors = subjects.Select(s => s.ProfessorId).Distinct().Count();
        if (distinctProfessors != 3)
            throw new ConflictException("Las materias deben ser de profesores distintos.");
        var emailExists = await _db.Students.AnyAsync(s => s.Email == req.Email);
        if (emailExists)
            throw new ConflictException("El email ya está registrado");

        var student = new Student { Name = req.Name.Trim(), Email = req.Email.Trim() };
        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        foreach (var sid in req.SubjectIds)
        {
            _db.Enrollments.Add(new Enrollment { StudentId = student.Id, SubjectId = sid });
        }
        await _db.SaveChangesAsync();
        return await MapDetailAsync(student.Id);
    }

    public async Task DeleteAsync(int id)
    {
        var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id);
        if (student == null)
            throw new NotFoundException("Estudiante no encontrado");
        _db.Students.Remove(student);
        await _db.SaveChangesAsync();
    }

    public async Task<List<StudentDetailDto>> GetAllAsync()
    {
        var students = await _db.Students
            .Include(s => s.Enrollments).ThenInclude(e => e.Subject).ThenInclude(su=>su.Professor)
            .ToListAsync();

        var enrollments = students.SelectMany(s => s.Enrollments).ToList();
        var classmatesLookup = enrollments
            .GroupBy(e => e.SubjectId)
            .ToDictionary(g => g.Key, g => g.Select(e => e.Student).Where(st=> st != null).Distinct().ToList());

        var list = new List<StudentDetailDto>();
        foreach (var s in students)
        {
            var subjectsDtos = s.Enrollments.Select(e => new StudentSubjectDto(e.SubjectId, e.Subject.Name, e.Subject.Professor.Name)).ToList();
            var classmatesPorMateria = new Dictionary<int, List<string>>();
            foreach (var e in s.Enrollments)
            {
                var mates = classmatesLookup[e.SubjectId]
                    .Where(st => st.Id != s.Id)
                    .Select(st => st.Name)
                    .Distinct()
                    .ToList();
                classmatesPorMateria[e.SubjectId] = mates;
            }
            list.Add(new StudentDetailDto(s.Id, s.Name, s.Email, subjectsDtos, classmatesPorMateria));
        }
        return list;
    }

    public async Task<StudentDetailDto?> GetByIdAsync(int id)
    {
        var student = await _db.Students
            .Include(s=>s.Enrollments).ThenInclude(e=>e.Subject).ThenInclude(su=>su.Professor)
            .FirstOrDefaultAsync(s=>s.Id == id);
        if (student == null) return null;
        return (await MapDetailAsync(id));
    }

    public async Task<ClassmatesResponseDto> GetClassmatesAsync(int id)
    {
        var student = await _db.Students
            .Include(s => s.Enrollments).ThenInclude(e => e.Subject)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (student == null)
            throw new NotFoundException("Estudiante no encontrado");

        var subjectIds = student.Enrollments.Select(e => e.SubjectId).ToList();
        var classmates = await _db.Enrollments
            .Include(e=>e.Student)
            .Include(e=>e.Subject)
            .Where(e => subjectIds.Contains(e.SubjectId))
            .ToListAsync();

        var resultSubjects = new List<ClassmatesPerSubjectDto>();
        foreach (var subjId in subjectIds)
        {
            var subject = classmates.First(e=>e.SubjectId==subjId).Subject;
            var mates = classmates
                .Where(e=>e.SubjectId==subjId && e.StudentId!=id)
                .Select(e=> new SimpleStudentDto(e.StudentId, e.Student.Name))
                .Distinct()
                .ToList();
            resultSubjects.Add(new ClassmatesPerSubjectDto(subjId, subject.Name, mates));
        }
        return new ClassmatesResponseDto(id, resultSubjects);
    }

    public async Task UpdateAsync(int id, UpdateStudentRequest req)
    {
        ValidateSubjectsLength(req.SubjectIds);
        var student = await _db.Students.Include(s=>s.Enrollments).FirstOrDefaultAsync(s => s.Id == id);
        if (student == null)
            throw new NotFoundException("Estudiante no encontrado");

        var subjects = await _db.Subjects.Include(s=>s.Professor).Where(s => req.SubjectIds.Contains(s.Id)).ToListAsync();
        if (subjects.Count != 3)
            throw new ValidationException("Debe seleccionar exactamente 3 materias existentes.");
        var distinctProfessors = subjects.Select(s => s.ProfessorId).Distinct().Count();
        if (distinctProfessors != 3)
            throw new ConflictException("Las materias deben ser de profesores distintos.");

        var emailExists = await _db.Students.AnyAsync(s => s.Email == req.Email && s.Id != id);
        if (emailExists)
            throw new ConflictException("El email ya está registrado");

        student.Name = req.Name.Trim();
        student.Email = req.Email.Trim();
        // replace enrollments
        _db.Enrollments.RemoveRange(student.Enrollments);
        foreach (var sid in req.SubjectIds)
        {
            _db.Enrollments.Add(new Enrollment { StudentId = student.Id, SubjectId = sid });
        }
        await _db.SaveChangesAsync();
    }

    private static void ValidateSubjectsLength(List<int> subjectIds)
    {
        if (subjectIds == null || subjectIds.Count != 3)
            throw new ValidationException("Debe seleccionar exactamente 3 materias");
        if (subjectIds.Distinct().Count() != 3)
            throw new ValidationException("Las materias no deben repetirse");
    }

    private async Task<StudentDetailDto> MapDetailAsync(int id)
    {
        var s = await _db.Students
            .Include(st=>st.Enrollments).ThenInclude(e=>e.Subject).ThenInclude(su=>su.Professor)
            .FirstAsync(st=>st.Id==id);
        var subjectsDtos = s.Enrollments.Select(e => new StudentSubjectDto(e.SubjectId, e.Subject.Name, e.Subject.Professor.Name)).ToList();

        var classmatesPorMateria = new Dictionary<int, List<string>>();
        foreach (var e in s.Enrollments)
        {
            var mates = await _db.Enrollments.Include(en=>en.Student)
                .Where(en=>en.SubjectId == e.SubjectId && en.StudentId != s.Id)
                .Select(en=>en.Student.Name)
                .Distinct().ToListAsync();
            classmatesPorMateria[e.SubjectId] = mates;
        }

        return new StudentDetailDto(s.Id, s.Name, s.Email, subjectsDtos, classmatesPorMateria);
    }
}
