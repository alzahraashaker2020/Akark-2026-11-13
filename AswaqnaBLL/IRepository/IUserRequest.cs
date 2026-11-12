using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaBLL.IRepository
{
    public interface IUserRequest
    {
        GuestInterestViewModel GuestInterestQuote(int orderId);
        int? ExistingGuestInterest(string visitorHash,int orderId);
        int CreateGuestInterest(GuestInterestViewModel model,string visitorHash);
        UserRequest GuestInterest(string visitorHash,int id);
        int ClaimGuestInterest(int userId,int id,string visitorHash);
        UserRequestCreateViewModel InterestQuote(int userId,int orderId);
        int CreateInterest(int userId,UserRequestCreateViewModel model);
        int? ExistingInterest(int userId,int orderId);
        UserRequestListViewModel Interests(int userId,int? status,int? clientId,int? orderId,int page);
        UserRequestThreadViewModel InterestThread(int userId,int id,int? beforeMessageId=null);
        void SendInterestMessage(int userId,UserRequestMessageViewModel model);
        void ChangeInterestStatus(int userId,int id,int status,byte[] rowVersion);
        byte[] ReadInterest(int userId,int id,byte[] rowVersion);
        UserRequestUpdateViewModel InterestUpdates(int userId,int id);
        int UnreadInterests(int userId);
        bool CanUseInterests(int userId);
        IEnumerable<UserRequest> GetUserRequests(int ID);
        UserRequest Find(int ID);
        IEnumerable<UserRequest> GetRequestToClient(int ID);
        void Add(UserRequest entity);
        void Update(UserRequest entity);
        void Delete(UserRequest entity);
       IEnumerable<UserRequest> GetAllRequest();
       
    }
}
