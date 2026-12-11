using Neox.Extensions.Roles.Shared;

namespace Neox.Aspire.Hosting.Keycloak;

/// <summary>
/// A Keycloak composite link: holders of <paramref name="Composite"/> also hold <paramref name="Child"/>.
/// </summary>
internal sealed record RealmRoleLink(string Composite, string Child);

/// <summary>
/// Turns catalog roles into Keycloak composite links.
/// </summary>
internal static class RealmRoleLinks {

    /// <summary>
    /// A role contains the roles it includes (<see cref="IRoleBuilder.DependsOf{TRole}"/>), transitively.
    /// A role accepted implicitly contains the role that accepts it: holding the accepting role never grants it.
    /// </summary>
    public static IReadOnlyList<RealmRoleLink> For(IEnumerable<IRole> roles, IReadOnlyDictionary<string, IRole> catalog) {
        ArgumentNullException.ThrowIfNull(roles);
        ArgumentNullException.ThrowIfNull(catalog);

        var links = new List<RealmRoleLink>();
        var visited = new HashSet<RealmRoleLink>();

        foreach (var role in roles) {
            Include(role, catalog, links, visited);

            foreach (var accepted in role.ImplicitRoles) {
                Add(new RealmRoleLink(accepted, role.Name), links, visited);

                if (catalog.TryGetValue(accepted, out var acceptedRole)) {
                    Include(acceptedRole, catalog, links, visited);
                }
            }
        }

        return links;
    }

    private static void Add(RealmRoleLink link, List<RealmRoleLink> links, HashSet<RealmRoleLink> visited) {
        if (visited.Add(link)) {
            links.Add(link);
        }
    }

    private static void Include(
        IRole role,
        IReadOnlyDictionary<string, IRole> catalog,
        List<RealmRoleLink> links,
        HashSet<RealmRoleLink> visited) {
        foreach (var included in role.IncludedRoles) {
            var link = new RealmRoleLink(role.Name, included);

            if (!visited.Contains(link)) {
                Add(link, links, visited);

                if (catalog.TryGetValue(included, out var includedRole)) {
                    Include(includedRole, catalog, links, visited);
                }
            }
        }
    }
}
