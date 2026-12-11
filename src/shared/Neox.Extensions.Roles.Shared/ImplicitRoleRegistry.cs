namespace Neox.Extensions.Roles.Shared;

internal sealed class ImplicitRoleRegistry : IImplicitRoleRegistry {
    private readonly List<string> _acceptedRoleNames = [];
    private readonly List<string> _roleNames = [];
    private readonly Type _self;

    public ImplicitRoleRegistry(Type self) {
        ArgumentNullException.ThrowIfNull(self);
        _self = self;
    }

    /// <summary>
    /// Roles passed to <see cref="Accept{TRole}"/>, without their dependents.
    /// </summary>
    public IReadOnlyList<string> AcceptedRoleNames => _acceptedRoleNames;

    public IReadOnlyList<string> RoleNames => _roleNames;

    public void Accept<TRole>()
            where TRole : IRole, new() {
        if (typeof(TRole) == _self) {
            return;
        }

        var role = RoleActivator.Create<TRole>();

        Add(_acceptedRoleNames, role.Name);
        Add(_roleNames, role.Name);

        foreach (var dependent in role.DependentRoles) {
            Add(_roleNames, dependent);
        }
    }

    private static void Add(List<string> names, string name) {
        if (!names.Contains(name, StringComparer.Ordinal)) {
            names.Add(name);
        }
    }
}
