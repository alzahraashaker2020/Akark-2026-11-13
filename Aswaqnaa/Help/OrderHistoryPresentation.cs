using System;
using System.Linq;
using AswaqnaDAL.Resources;
namespace Aswaqnaa.Help
{
    public static class OrderHistoryPresentation
    {
        public static string Action(string action)=>action=="Baseline"?Labels.OrderHistoryBaseline:action=="Created"?Labels.OrderHistoryCreated:action=="Published"?Labels.OrderHistoryPublished:action=="Paused"?Labels.OrderHistoryPaused:action=="Republished"?Labels.OrderHistoryRepublished:action=="Deleted"?Labels.OrderHistoryDeleted:action=="MediaUpdated"?Labels.OrderHistoryMediaUpdated:Labels.OrderHistoryUpdated;
        public static string Source(string source)=>source=="Api"?Labels.OrderHistoryApi:source=="Web"?Labels.OrderHistoryWeb:Labels.OrderHistorySystem;
        public static string Field(string field)=>field=="Title"?Labels.OrderHistoryTitle:field=="Description"?Labels.OrderHistoryDescription:field=="Price"?Labels.OrderHistoryPrice:field=="Status"?Labels.OrderHistoryStatus:field=="Location"?Labels.OrderHistoryLocation:field=="Operation"?Labels.OrderHistoryOperation:field=="Category"?Labels.OrderHistoryCategory:field=="Dates"?Labels.OrderHistoryDates:field=="Photos"?Labels.OrderHistoryPhotos:field=="Specifications"?Labels.OrderHistorySpecifications:field=="Owner"?Labels.OrderHistoryOwner:string.Empty;
        public static string Fields(string fields)=>string.Join(" · ",(fields??string.Empty).Split(',').Select(Field).Where(s=>!string.IsNullOrEmpty(s)));
    }
}
