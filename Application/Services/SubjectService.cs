using AcademicRegistry.Application.DTOs;
using AcademicRegistry.Application.Interfaces;
using AcademicRegistry.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademicRegistry.Application.Services;

public class SubjectService : ISubjectService
{
    private readonly AcademicDbContext _db;
    public SubjectService(AcademicDbContext db) => _db = db;

    public async Task<List<SubjectDto>> GetAllAsync()
    {
        var data = await _db.Subjects.Include(s=>s.Professor).ToListAsync();
        return data.Select(s=> new SubjectDto(s.Id, s.Name, s.Credits, s.ProfessorId, s.Professor.Name)).ToList();
    }

    public async Task<SubjectDto?> GetByIdAsync(int id)
    {
        var s = await _db.Subjects.Include(s=>s.Professor).FirstOrDefaultAsync(s=>s.Id==id);
        if (s == null) return null;
        return new SubjectDto(s.Id, s.Name, s.Credits, s.ProfessorId, s.Professor.Name);
    }
}
