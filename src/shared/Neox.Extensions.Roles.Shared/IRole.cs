namespace Neox.Extensions.Roles.Shared;

/// <summary>
/// A leaf role with a fully-qualified name and optional dependents.
/// </summary>
public interface IRole : IRoleParent {

    /// <summary>
    /// Role names this role also accepts, including transitive <see cref="IRoleBuilder.DependsOf{TRole}"/>.
    /// Union of <see cref="IncludedRoles"/> and the roles accepted through <see cref="IRoleParent.AcceptImplicitly"/>.
    /// </summary>
    IReadOnlyList<string> DependentRoles { get; }

    /// <summary>
    /// Roles accepted in place of this role through <see cref="IRoleParent.AcceptImplicitly"/> on a parent.
    /// An identity provider grants this role to holders of each of them, never the reverse.
    /// </summary>
    IReadOnlyList<string> ImplicitRoles => [];

    /// <summary>
    /// Roles this role includes through transitive <see cref="IRoleBuilder.DependsOf{TRole}"/>,
    /// without the roles they accept implicitly. A holder of this role also holds each of them.
    /// </summary>
    IReadOnlyList<string> IncludedRoles => DependentRoles;

    /// <summary>
    /// Fully-qualified dotted role name (for example <c>Billing.Admin</c>).
    /// </summary>
    string Name { get; }
}
