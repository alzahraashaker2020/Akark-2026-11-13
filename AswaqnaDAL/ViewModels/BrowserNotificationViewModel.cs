using System;
namespace AswaqnaDAL.ViewModels
{
    public class BrowserNotificationViewModel
    {
        public string Key { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public DateTime OccurredOn { get; set; }
    }
}
