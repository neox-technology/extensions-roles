using Neox.Extensions.Roles.Shared;

namespace Neox.Aspire.Hosting.Keycloak.Tests;

/// <summary>
/// Keycloak composites from a role catalog: a role accepted implicitly contains the accepting role,
/// so holding the accepting role never grants the accepted one; DependsOf keeps including.
/// </summary>
public sealed class RealmRoleLinksTests {

    private static readonly IReadOnlyDictionary<string, IRole> Catalog = RoleCatalog.All(typeof(TeamRoles).Assembly)
        .ToDictionary(role => role.Name, StringComparer.Ordinal);

    [Fact]
    public void Accepted_collection_role_contains_the_accepting_role() {
        var links = Links<TeamRoles.Team>();

        Assert.Contains(new RealmRoleLink("Team.Administrateur", "Team.Commercial"), links);
        Assert.DoesNotContain(new RealmRoleLink("Team.Commercial", "Team.Administrateur"), links);
    }

    [Fact]
    public void Accepted_root_role_contains_every_role_and_keeps_its_own_inclusions() {
        var links = Links<TeamRoles.Team>();

        Assert.Contains(new RealmRoleLink("RootAdministrator", "Team.Administrateur"), links);
        Assert.Contains(new RealmRoleLink("RootAdministrator", "Team.Commercial"), links);
        Assert.Contains(new RealmRoleLink("RootAdministrator", "manage-organizations"), links);
    }

    [Fact]
    public void Depends_of_still_includes() {
        var links = Links<TeamRoles.Billing>();

        Assert.Contains(new RealmRoleLink("Billing.Writer", "Billing.Reader"), links);
        Assert.DoesNotContain(new RealmRoleLink("Billing.Reader", "Billing.Writer"), links);
    }

    [Fact]
    public void No_role_grants_a_role_that_is_accepted_in_its_place() {
        var links = Links<TeamRoles.Billing>().Concat(Links<TeamRoles.Team>()).ToList();

        Assert.DoesNotContain(links, link => link.Child == "RootAdministrator");
        Assert.DoesNotContain(links, link => link.Child == "Team.Administrateur" && link.Composite != "RootAdministrator");
    }

    private static IReadOnlyList<RealmRoleLink> Links<TCollection>()
        where TCollection : IRoleCollection, new() =>
        RealmRoleLinks.For(RoleCatalog.Under<TCollection>().Select(composition => Catalog[composition.Name]), Catalog);
}
