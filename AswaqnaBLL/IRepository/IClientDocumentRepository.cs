using System;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;

namespace AswaqnaBLL.IRepository
{
    public interface IClientDocumentRepository
    {
        ClientTypeDocument FindRule(int id);
        ClientDocument Find(int id);
        ClientDocumentFile FindFile(int id);
        ClientDocumentListViewModel List(int page, int? clientId = null);
        bool IsLatest(ClientDocument document);
        bool CanApprove(ClientDocument document);
        void Add(ClientDocument document, int userId);
        void Review(int id, int reviewerId, byte[] rowVersion, int decision, string note);
    }
}
