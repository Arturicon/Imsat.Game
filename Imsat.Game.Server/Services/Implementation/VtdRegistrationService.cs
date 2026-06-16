using Imsat.Game.Server.WebApi;
using Imsat.Game.Server.WebApi.Request_Response;

namespace Imsat.Game.Server.Services.Implementation
{
    public class VtdRegistrationService
    {
        public Dictionary<Guid, VtdRegistrationRequest> _users = new Dictionary<Guid, VtdRegistrationRequest>();

        public bool TryGetVtdSecrets(Guid guid, out VtdRegistrationRequest secret)
        {
            return _users.TryGetValue(guid, out secret);
        }

        public Guid Registraion(VtdRegistrationRequest request)
        {
            var guid = Guid.NewGuid();
            _users[guid] = request;
            return guid;
        }
    }
}
