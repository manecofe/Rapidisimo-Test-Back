using AcademicRegistry.Application.DTOs;
using FluentValidation;

namespace AcademicRegistry.Application.Validation;

public class CreateStudentRequestValidator : AbstractValidator<CreateStudentRequest>
{
    public CreateStudentRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Email).NotEmpty().MaximumLength(160).EmailAddress();
        RuleFor(x => x.SubjectIds)
            .NotNull()
            .Must(list => list.Count == 3).WithMessage("Debe seleccionar exactamente 3 materias")
            .Must(list => list.Distinct().Count() == 3).WithMessage("Las materias no deben repetirse");
    }
}

public class UpdateStudentRequestValidator : AbstractValidator<UpdateStudentRequest>
{
    public UpdateStudentRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Email).NotEmpty().MaximumLength(160).EmailAddress();
        RuleFor(x => x.SubjectIds)
            .NotNull()
            .Must(list => list.Count == 3).WithMessage("Debe seleccionar exactamente 3 materias")
            .Must(list => list.Distinct().Count() == 3).WithMessage("Las materias no deben repetirse");
    }
}
