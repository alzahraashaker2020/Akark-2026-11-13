using AswaqnaDAL.Models;
namespace AswaqnaDAL.ViewModels
{
    public class AccountCardViewModel
    {
        public AppUsers Account { get; set; }
        public int RecordId { get; set; }
        public string Controller { get; set; }
        public string EditAction { get; set; }
        public string DetailsAction { get; set; }
        public string DeleteAction { get; set; }
    }
}
