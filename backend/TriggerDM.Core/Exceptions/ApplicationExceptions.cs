namespace TriggerDM.Core.Exceptions;

public class ApplicationException : Exception
{
    public string Code { get; set; }
    public int StatusCode { get; set; }

    public ApplicationException(string message, string code = "INTERNAL_ERROR", int statusCode = 500) 
        : base(message)
    {
        Code = code;
        StatusCode = statusCode;
    }
}

public class ValidationException : ApplicationException
{
    public Dictionary<string, string[]> Errors { get; set; }

    public ValidationException(string message, Dictionary<string, string[]> errors = null) 
        : base(message, "VALIDATION_ERROR", 400)
    {
        Errors = errors ?? new();
    }
}

public class NotFoundException : ApplicationException
{
    public NotFoundException(string resource, string id) 
        : base($"{resource} with ID {id} not found", "NOT_FOUND", 404)
    {
    }
}

public class UnauthorizedException : ApplicationException
{
    public UnauthorizedException(string message) 
        : base(message, "UNAUTHORIZED", 401)
    {
    }
}

public class ForbiddenException : ApplicationException
{
    public ForbiddenException(string message) 
        : base(message, "FORBIDDEN", 403)
    {
    }
}

public class ConflictException : ApplicationException
{
    public ConflictException(string message) 
        : base(message, "CONFLICT", 409)
    {
    }
}
