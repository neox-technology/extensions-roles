namespace Neox.Extensions.Roles.Shared.Tests;

/// <summary>
/// DependsOf includes a role; AcceptImplicitly makes a role accepted in place of another.
/// An identity provider must grant the included role to the holder, and the holder's role to the accepted one, never the reverse.
/// </summary>
public sealed class IncludedRoleTests {

    [Fact]
    public void Accepted_role_is_not_included() {
        Assert.Empty(new Reader().IncludedRoles);
    }

    [Fact]
    public void Administrator_has_no_implicit_role() {
        Assert.Empty(new SampleRoles.Administrator().ImplicitRoles);
    }

    [Fact]
    public void Collection_and_root_accepted_roles_are_implicit() {
        Assert.Equal(["Security.Owner", "Administrator"], new Security.User().ImplicitRoles);
    }

    [Fact]
    public void Depends_of_includes_transitively_without_the_accepted_roles() {
        Assert.Equal(["Billing.Writer", "Billing.Reader"], new Admin().IncludedRoles);
    }

    [Fact]
    public void Implicit_roles_hold_only_the_directly_accepted_role() {
        Assert.Equal(["Administrator"], new Writer().ImplicitRoles);
    }

    [Fact]
    public void Writer_includes_reader_only() {
        Assert.Equal(["Billing.Reader"], new Writer().IncludedRoles);
    }
}
