namespace AcademicRegistry.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}

public class NotFoundException : DomainException
{
    public NotFoundException(string message) : base(message) { }
}

public class ConflictException : DomainException
{
    public ConflictException(string message) : base(message) { }
}

public class ValidationException : DomainException
{
    public IEnumerable<string> Errors { get; }
    public ValidationException(string message, IEnumerable<string>? errors = null) : base(message)
    {
        Errors = errors ?? Enumerable.Empty<string>();
    }
}