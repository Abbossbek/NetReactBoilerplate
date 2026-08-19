namespace NetReactBoilerplate.Domain.Exceptions;

/// <summary>
/// Base class for domain-level exceptions. Throw these from aggregates
/// or domain services when an invariant is violated.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException() { }

    protected DomainException(string message)
        : base(message) { }

    protected DomainException(string message, Exception innerException)
        : base(message, innerException) { }
}
