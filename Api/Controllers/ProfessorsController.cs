using AcademicRegistry.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AcademicRegistry.Api.Controllers;

[ApiController]
[Route("api/v1/professors")]
public class ProfessorsController : ControllerBase
{
    private readonly IProfessorService _service;
    public ProfessorsController(IProfessorService service) => _service = service;

    /// <summary>
    /// Lista todos los profesores con cantidad de materias.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>
    /// Obtiene un profesor por id.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id)
    {
        var p = await _service.GetByIdAsync(id);
        if (p == null) return NotFound(new { error = new { code = "NOT_FOUND", message = "Profesor no encontrado" } });
        return Ok(p);
    }
}
