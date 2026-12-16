
namespace BusinessFlow.Application.Exceptions;

public sealed class TenantViolationException : InvalidOperationException
{
    public TenantViolationException(string message)
        : base(message)
    {
    }
}
