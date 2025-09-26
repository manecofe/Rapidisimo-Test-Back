using AcademicRegistry.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AcademicRegistry.Api.Controllers;

[ApiController]
[Route("api/v1/subjects")]
public class SubjectsController : ControllerBase
{
    private readonly ISubjectService _service;
    public SubjectsController(ISubjectService service) => _service = service;

    /// <summary>
    /// Lista todas las materias con su profesor.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>
    /// Obtiene una materia por id.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id)
    {
        var s = await _service.GetByIdAsync(id);
        if (s == null) return NotFound(new { error = new { code = "NOT_FOUND", message = "Materia no encontrada" } });
        return Ok(s);
    }
}
