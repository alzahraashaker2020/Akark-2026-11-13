using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
namespace AswaqnaDAL.ViewModels
{
    public class UserRequestCreateViewModel
    {
        public int OrderId { get; set; }
        [StringLength(2000,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.InterestMessageLength))]
        [Display(Name=nameof(Labels.InterestOptionalMessage),ResourceType=typeof(Labels))]
        public string Message { get; set; }
        public string OrderTitle { get; set; }
        public int InterestType { get; set; }
    }
    public class UserRequestMessageViewModel
    {
        public int RequestId { get; set; }
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.InterestMessageRequired))]
        [StringLength(2000,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.InterestMessageLength))]
        public string Body { get; set; }
        public string OperationKey { get; set; }
    }
    public class UserRequestThreadViewModel
    {
        public UserRequest Request { get; set; }
        public List<UserRequestMessage> Messages { get; set; }
        public List<UserRequestEvent> Events { get; set; }
        public int ActorId { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsCustomer { get; set; }
        public bool ListingVisible { get; set; }
        public bool HasOlder { get; set; }
        public int? BeforeMessageId { get; set; }
        public UserRequestMessageViewModel Reply { get; set; } = new UserRequestMessageViewModel();
    }
    public class UserRequestUpdateViewModel
    {
        public int LastMessageId { get; set; }
        public int LastEventId { get; set; }
        public int Status { get; set; }
    }
    public class UserRequestListViewModel
    {
        public List<UserRequest> Requests { get; set; }
        public List<Clients> Merchants { get; set; }
        public bool IsCustomer { get; set; }
        public bool IsAdmin { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
        public int? Status { get; set; }
        public int? ClientId { get; set; }
        public int? OrderId { get; set; }
        public int UnreadCount { get; set; }
    }
}
