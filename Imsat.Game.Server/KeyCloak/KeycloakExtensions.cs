using Imsat.Web.Keycloak;
using static System.Formats.Asn1.AsnWriter;

namespace Imsat.Game.Server.KeyCloak
{
    public static class KeycloakExtensions
    {
        public static KeycloakSettings FromConfiguration(this KeycloakSettings keyckoak, IConfigurationSection section)
        {
            return new KeycloakSettings
            {
                BaseAddress = section[nameof(keyckoak.BaseAddress)],
                ClientId = section[nameof(keyckoak.ClientId)],
                Realm = section[nameof(keyckoak.Realm)],
                Authority = section[nameof(keyckoak.Authority)],
                Audience = section[nameof(keyckoak.Audience)],
                Metadata = section[nameof(keyckoak.Metadata)],
                TokenEndpoint = section[nameof(keyckoak.TokenEndpoint)],
                ClientSecret = section[nameof(keyckoak.ClientSecret)] ?? "",
                Scope = section.GetSection(nameof(Scope)).Get<string[]>() ?? new string[0]
            };
        }
    }
}
