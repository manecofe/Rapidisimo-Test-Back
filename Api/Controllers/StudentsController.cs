using AcademicRegistry.Application.DTOs;
using AcademicRegistry.Application.Interfaces;
using AcademicRegistry.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace AcademicRegistry.Api.Controllers;

[ApiController]
[Route("api/v1/students")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;
    public StudentsController(IStudentService service) => _service = service;

    /// <summary>
    /// Obtiene todos los estudiantes con sus materias y compañeros por materia.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>
    /// Obtiene un estudiante por id con materias y compañeros.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id)
    {
        var s = await _service.GetByIdAsync(id);
        if (s == null) return NotFound(new { error = new { code = "NOT_FOUND", message = "Estudiante no encontrado" } });
        return Ok(s);
    }

    /// <summary>
    /// Obtiene los compañeros por cada materia del estudiante.
    /// </summary>
    [HttpGet("{id:int}/classmates")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetClassmates(int id)
    {
        var result = await _service.GetClassmatesAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Crea un nuevo estudiante asignándole exactamente 3 materias de profesores distintos.
    /// </summary>
    /// <param name="request">Datos del estudiante y lista de 3 IDs de materias.</param>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateStudentRequest request)
    {
        var created = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>
    /// Actualiza un estudiante reemplazando completamente sus 3 materias.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentRequest request)
    {
        await _service.UpdateAsync(id, request);
        return NoContent();
    }

    /// <summary>
    /// Elimina un estudiante y sus inscripciones asociadas.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
