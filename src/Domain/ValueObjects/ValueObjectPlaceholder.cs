namespace NetReactBoilerplate.Domain.ValueObjects;

/// <summary>
/// Reserved for domain value objects. Inherit from <see cref="Common.ValueObject"/>
/// to get structural equality based on <c>GetEqualityComponents</c>.
/// </summary>
public abstract class ValueObjectPlaceholder
{
    protected abstract IEnumerable<object> GetEqualityComponents();
}
