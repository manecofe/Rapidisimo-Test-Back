using Microsoft.AspNetCore.Mvc;

namespace AcademicRegistry.Api.Controllers;

[ApiController]
[Route("api/v1/meta")]
public class MetaController : ControllerBase
{
    [HttpGet("rules")]
    public IActionResult GetRules()
    {
        return Ok(new
        {
            requiredSubjects = 3,
            totalSubjects = 10,
            distinctProfessorsRequired = true,
            creditsPerSubject = 3
        });
    }
}
