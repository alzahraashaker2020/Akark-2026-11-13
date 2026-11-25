using System;
using System.Linq;
using System.Collections.Generic;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
namespace Aswaqnaa.Help {
public static class OrganicListingPage {
public static List<OrderViewModel> Load(IQueryable<Orders> source,int page,string sort,DateTime at,int total,out int paginationTotal,IEnumerable<OrderViewModel> paid=null){
const int size=9;
if(sort=="price-asc"||sort=="price-desc"){paginationTotal=total;page=Math.Clamp(page,1,Math.Max(1,(total+size-1)/size));var natural=sort=="price-asc"?source.OrderBy(o=>o.Value).ThenByDescending(o=>o.Id):source.OrderByDescending(o=>o.Value).ThenByDescending(o=>o.Id);return natural.Skip((page-1)*size).Take(size).Select(PropertyCardQuery.Select(at)).ToList();}
var paidRows=(paid??Array.Empty<OrderViewModel>()).ToList();var paidIds=paidRows.Select(c=>c.Id).ToList();var keys=paidRows.GroupBy(c=>c.ClientId??-c.User_Id).ToList();var one=keys.Where(g=>g.Count()==1).Select(g=>g.Key).ToList();var two=keys.Where(g=>g.Count()>=2).Select(g=>g.Key).ToList();IQueryable<Orders> fair;
if(sort=="price-asc")fair=source.Where(o=>source.Where(p=>(p.ClientId??-p.User_Id)==(o.ClientId??-o.User_Id)&&(p.Value<o.Value||(p.Value==o.Value&&p.Id>o.Id))).Take(2).Count()<(one.Contains(o.ClientId??-o.User_Id)?1:2));
else if(sort=="price-desc")fair=source.Where(o=>source.Where(p=>(p.ClientId??-p.User_Id)==(o.ClientId??-o.User_Id)&&(p.Value>o.Value||(p.Value==o.Value&&p.Id>o.Id))).Take(2).Count()<(one.Contains(o.ClientId??-o.User_Id)?1:2));
else fair=source.Where(o=>source.Where(p=>(p.ClientId??-p.User_Id)==(o.ClientId??-o.User_Id)&&(p.DateIn>o.DateIn||(p.DateIn==o.DateIn&&p.Id>o.Id))).Take(2).Count()<(one.Contains(o.ClientId??-o.User_Id)?1:2));
IOrderedQueryable<Orders> Sorted(IQueryable<Orders> q)=>sort=="price-asc"?q.OrderBy(o=>o.Value).ThenByDescending(o=>o.Id):sort=="price-desc"?q.OrderByDescending(o=>o.Value).ThenByDescending(o=>o.Id):q.OrderByDescending(o=>o.DateIn).ThenByDescending(o=>o.Id);
fair=fair.Where(o=>!paidIds.Contains(o.Id)&&!two.Contains(o.ClientId??-o.User_Id));var first=Sorted(fair).Take(size).Select(o=>o.Id).ToList();
// The first page may be deliberately shorter; all remaining listings remain reachable.
paginationTotal=total==0?0:total+size-first.Count;
page=Math.Clamp(page,1,Math.Max(1,(paginationTotal+size-1)/size));
var rows=page==1?Sorted(source.Where(o=>first.Contains(o.Id))):Sorted(source.Where(o=>!first.Contains(o.Id))).Skip((page-2)*size).Take(size);
return rows.Select(PropertyCardQuery.Select(at)).ToList();
}
}}
