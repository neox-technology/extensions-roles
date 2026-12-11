namespace Neox.Extensions.Roles.Shared;

internal sealed class RoleBuilder : IRoleBuilder {
    private readonly List<string> _dependentRoles = [];
    private readonly List<string> _includedRoles = [];

    public IReadOnlyList<string> Build() => _dependentRoles.Distinct(StringComparer.Ordinal).ToArray();

    public IReadOnlyList<string> BuildIncluded() => _includedRoles.Distinct(StringComparer.Ordinal).ToArray();

    public IRoleBuilder DependsOf<TRole>()
            where TRole : IRole, new() {
        var role = RoleActivator.Create<TRole>();

        _dependentRoles.Add(role.Name);
        _dependentRoles.AddRange(role.DependentRoles);
        _includedRoles.Add(role.Name);
        _includedRoles.AddRange(role.IncludedRoles);
        return this;
    }
}
