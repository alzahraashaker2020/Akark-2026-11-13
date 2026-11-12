using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
namespace Aswaqnaa.Help
{
    public static class UserRequestPresentation
    {
        public static string Status(UserRequest r)=>!r.IsInterest?Labels.InterestLegacy:r.State==0?Labels.InterestNew:r.State==1?Labels.InterestContacted:r.State==2?Labels.InterestClosed:Labels.InterestCancelled;
        public static string Kind(UserRequest r)=>r.InterestType==2?Labels.InterestBuy:r.InterestType==1?Labels.InterestRent:Labels.InterestLegacy;
        public static string Name(AppUsers u)=>string.IsNullOrWhiteSpace(u?.RealName)?u?.UserName:u.RealName;
        public static string CustomerName(UserRequest request)=>request.UserId.HasValue?Name(request.user):request.ContactName??Labels.GuestSender;
        public static string Event(string type)=>type=="AccountLinked"?Labels.GuestAccountLinked:type=="Created"?Labels.InterestEventCreated:type=="Contacted"?Labels.InterestEventContacted:type=="Closed"?Labels.InterestEventClosed:type=="Cancelled"?Labels.InterestEventCancelled:Labels.InterestEventReopened;
    }
}
