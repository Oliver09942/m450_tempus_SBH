namespace Tempus.Web.Tests;

public class RoleMatrixTests
{
    [Fact]
    public void Demo_accounts_are_complete() =>
        Assert.Equal(6 + 43, RoleMatrix.Accounts.Length);

    [Fact]
    public void Every_role_has_an_account() =>
        Assert.Equal(Enum.GetValues<Role>().Length, RoleMatrix.Representatives.Length);

    [Fact]
    public void Endpoints_are_unique() =>
        Assert.Equal(RoleMatrix.Endpoints.Length, RoleMatrix.Endpoints.Select(e => e.ToString()).Distinct().Count());

    [Fact]
    public void Development_lead_sees_all_projects_but_no_personnel_data()
    {
        Assert.True(RoleMatrix.Endpoints.Single(e => e.Path == "/api/project-report").IsAllowed(Role.DevelopmentLead, false));
        Assert.False(RoleMatrix.Endpoints.Single(e => e.Path == "/api/hr/hours").IsAllowed(Role.DevelopmentLead, false));
    }
}
