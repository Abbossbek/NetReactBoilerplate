using NetReactBoilerplate.Domain.Constants;
using NUnit.Framework;
using Shouldly;

namespace NetReactBoilerplate.Domain.UnitTests;

/// <summary>
/// Smoke tests for the Domain layer. They do not depend on any feature
/// — they only verify the value object base class and the constants
/// resolve correctly.
/// </summary>
[TestFixture]
public class DomainSmokeTests
{
    [Test]
    public void Roles_Administrator_IsNamedConsistently()
    {
        Roles.Administrator.ShouldBe("Administrator");
    }

    [Test]
    public void ValueObject_Equality_BasedOnComponents()
    {
        var left = new TestValueObject("a", 1);
        var right = new TestValueObject("a", 1);
        var different = new TestValueObject("a", 2);

        left.Equals(right).ShouldBeTrue();
        left.Equals(different).ShouldBeFalse();
        left.GetHashCode().ShouldBe(right.GetHashCode());
    }

    private sealed class TestValueObject(string s, int i) : Common.ValueObject
    {
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return s;
            yield return i;
        }
    }
}
