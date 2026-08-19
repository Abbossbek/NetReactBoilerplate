using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetReactBoilerplate.Application.FunctionalTests.Infrastructure;
using NetReactBoilerplate.Infrastructure.Identity;

namespace NetReactBoilerplate.Application.FunctionalTests;

/// <summary>
/// Smoke tests that exercise the full pipeline: Aspire App Host -> PostgreSQL -> Web API -> Identity.
/// They do not depend on any domain feature; they only verify the platform is up and auth works.
/// </summary>
[TestFixture]
public class SmokeTests
{
    [Test]
    public async Task OpenApiDocument_IsReachable()
    {
        using var factory = new WebApiFactory(GetConnectionString());
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/openapi/v1.json");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.ShouldContain("NetReactBoilerplate");
    }

    [Test]
    public async Task RegisterEndpoint_AcceptsNewUser()
    {
        using var factory = new WebApiFactory(GetConnectionString());
        using var client = factory.CreateClient();

        var email = $"smoke-{Guid.NewGuid():N}@local";
        var response = await client.PostAsJsonAsync("/api/Users/register", new
        {
            email,
            password = "Smoke1234!",
        });

        response.StatusCode.ShouldBeOneOf(HttpStatusCode.OK, HttpStatusCode.Created);
    }

    [Test]
    public async Task LoginEndpoint_RejectsUnknownUser()
    {
        using var factory = new WebApiFactory(GetConnectionString());
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Users/login", new
        {
            email = "nobody@nowhere",
            password = "wrong",
        });

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Test]
    public async Task IdentitySchema_DefaultUsersSeededByInitialiser()
    {
        using var scope = FunctionalTestSetup.ScopeFactory.CreateScope();
        var userManager = scope.ServiceProvider
            .GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<ApplicationUser>>();

        var admin = await userManager.FindByEmailAsync("administrator@localhost");

        admin.ShouldNotBeNull();
        admin!.UserName.ShouldBe("administrator@localhost");
    }

    private static string GetConnectionString()
    {
        var connection = FunctionalTestSetup.ScopeFactory
            .CreateScope()
            .ServiceProvider
            .GetRequiredService<IConfiguration>()
            .GetConnectionString("NetReactBoilerplateDb");

        connection.ShouldNotBeNullOrWhiteSpace();
        return connection!;
    }
}
