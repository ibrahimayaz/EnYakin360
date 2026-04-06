namespace EnYakin360.Domain.Exceptions;

public class ForbiddenException : DomainException
{
    public ForbiddenException(string message = "Bu işlem için yetkiniz yok.") : base(message) { }
}
