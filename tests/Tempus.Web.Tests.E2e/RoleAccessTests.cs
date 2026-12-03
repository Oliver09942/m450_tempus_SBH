using System.Net;

namespace Tempus.Web.Tests.E2e;

/// <summary>
/// R1: every endpoint x role representative x own/foreign data, driven by <see cref="RoleMatrix"/>.
/// Each case runs against its own copy of the demo database, so cases cannot influence each other.
/// </summary>
public class RoleAccessTests
{
    public static TheoryData<Endpoint, string, bool, bool> Cases() => RoleMatrix.CrossProduct();

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Endpoint_access_follows_the_role_matrix(Endpoint endpoint, string login, bool foreign, bool allowed)
    {
        using var factory = new TempusFactory(db => RequestCatalog.Arrange(endpoint, db));
        Context context;
        using (var db = factory.Open()) context = Context.Load(db, login);
        using var request = RequestCatalog.Build(endpoint, foreign, context);
        if (request == null) return; // the API has no foreign variant for this endpoint

        var client = await factory.LoginAsync(login);
        var response = await client.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        var label = $"{login} -> {endpoint} ({(foreign ? "foreign" : "own")}): {(int)response.StatusCode} {body}";

        if (allowed)
        {
            Assert.True(response.IsSuccessStatusCode, "Expected success. " + label);
            return;
        }

        // Business-rule rejection (400, "Buchung nicht gefunden") is also a rejection for foreign entries.
        var expected = endpoint.Path.StartsWith("/api/entries/") ? HttpStatusCode.BadRequest : HttpStatusCode.Forbidden;
        Assert.True(response.StatusCode == expected, $"Expected {(int)expected}. " + label);

        if (endpoint.Method == "DELETE" && endpoint.Path.StartsWith("/api/entries/"))
        {
            using var db = factory.Open();
            Assert.Equal(1, Dapper.SqlMapper.ExecuteScalar<int>(db, "select count(*) from entries where id=@id", new { id = context.OtherEntryId }));
        }
    }

    public static TheoryData<Endpoint> AnonymousCases() => RoleMatrix.Anonymous();

    [Theory]
    [MemberData(nameof(AnonymousCases))]
    public async Task Without_session_every_endpoint_returns_401(Endpoint endpoint)
    {
        using var factory = new TempusFactory(db => RequestCatalog.Arrange(endpoint, db));
        using var request = RequestCatalog.Build(endpoint, false, Context.Dummy) ?? RequestCatalog.Build(endpoint, true, Context.Dummy)!;
        var response = await factory.CreateAnonymousClient().SendAsync(request);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(AnonymousCases))]
    public async Task Writes_without_the_X_Tempus_header_are_rejected_even_when_logged_in(Endpoint endpoint)
    {
        if (endpoint.Method == "GET") return;
        using var factory = new TempusFactory(db => RequestCatalog.Arrange(endpoint, db));
        var login = endpoint.Own.Concat(endpoint.Foreign).Select(r => RoleMatrix.Representatives.First(a => a.Role == r).Login).First();
        Context context;
        using (var db = factory.Open()) context = Context.Load(db, login);
        using var request = RequestCatalog.Build(endpoint, false, context) ?? RequestCatalog.Build(endpoint, true, context)!;

        var session = await factory.LoginAsync(login); // obtain the cookie via a client that sends the header
        session.DefaultRequestHeaders.Remove("X-Tempus");
        var response = await session.SendAsync(request);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
