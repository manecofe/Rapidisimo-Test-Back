using AcademicRegistry.Application.DTOs;
using AcademicRegistry.Application.Interfaces;
using AcademicRegistry.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademicRegistry.Application.Services;

public class ProfessorService : IProfessorService
{
    private readonly AcademicDbContext _db;
    public ProfessorService(AcademicDbContext db) => _db = db;

    public async Task<List<ProfessorDto>> GetAllAsync()
    {
        var profs = await _db.Professors.Include(p=>p.Subjects).ToListAsync();
        return profs.Select(p=> new ProfessorDto(p.Id, p.Name, p.Subjects.Count)).ToList();
    }

    public async Task<ProfessorDto?> GetByIdAsync(int id)
    {
        var p = await _db.Professors.Include(p=>p.Subjects).FirstOrDefaultAsync(p=>p.Id==id);
        if (p == null) return null;
        return new ProfessorDto(p.Id, p.Name, p.Subjects.Count);
    }
}
