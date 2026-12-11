using Neox.Extensions.Roles.Provisioning.Keycloak;
using Neox.Extensions.Roles.Shared;

namespace Neox.Aspire.Hosting.Keycloak.Tests;

/// <summary>
/// Catalog shaped like a product: a root administrator accepted everywhere, which includes a Keycloak built-in role,
/// a collection that accepts its own administrator, and a DependsOf chain.
/// </summary>
public sealed class TeamRoles : RoleRoot {

    public override void AcceptImplicitly(IImplicitRoleRegistry registry) =>
        registry.Accept<RootAdministrator>();

    public sealed class RootAdministrator : Role<TeamRoles> {

        public RootAdministrator() : base("RootAdministrator", role => role.DependsOf<ManageOrganizations>()) {
        }
    }

    public sealed class Billing : RoleCollection<TeamRoles> {

        public Billing() : base("Billing") {
        }

        public sealed class Reader : Role<Billing> {

            public Reader() : base("Reader") {
            }
        }

        public sealed class Writer : Role<Billing> {

            public Writer() : base("Writer", role => role.DependsOf<Reader>()) {
            }
        }
    }

    public sealed class Team : RoleCollection<TeamRoles> {

        public Team() : base("Team") {
        }

        public override void AcceptImplicitly(IImplicitRoleRegistry registry) =>
            registry.Accept<Administrateur>();

        public sealed class Administrateur : Role<Team> {

            public Administrateur() : base("Administrateur") {
            }
        }

        public sealed class Commercial : Role<Team> {

            public Commercial() : base("Commercial") {
            }
        }
    }
}
