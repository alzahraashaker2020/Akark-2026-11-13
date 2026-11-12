using System;
using X.PagedList;
namespace Aswaqnaa.Models{
 public class PropertyPaginationViewModel{
  public IPagedList Pages {get;set;}
  public Func<int,string> PageUrl {get;set;}
 }
}