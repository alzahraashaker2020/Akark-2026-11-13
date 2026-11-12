using System.Collections.Generic;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
namespace AswaqnaBLL.IRepository
{
    public interface IClientUserRepository
    {
        ClientUserContext Resolve(int userId, bool admin = false, int? clientId = null);
        IEnumerable<ClientUsers> List(int clientId);
        ClientUsers Find(int id);
        bool CanAssign(ClientUserContext actor, ClientUserRole role);
        void Add(ClientUserContext actor, ClientUserViewModel model);
        void Update(ClientUserContext actor, ClientUserViewModel model, byte[] rowVersion);
        void Deactivate(ClientUserContext actor, int id, byte[] rowVersion);
    }
}
