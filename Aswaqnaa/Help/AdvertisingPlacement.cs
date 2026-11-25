using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
namespace Aswaqnaa.Help {
public static class AdvertisingPlacement {
public static List<OrderViewModel> Cards(AswaknaContext db,IQueryable<Orders> eligible,string[] kinds){
var now=DateTime.UtcNow;var tick=now.Ticks/TimeSpan.TicksPerMinute;var seed=(tick*48271)%2147483647L;var ids=eligible.Select(o=>o.Id);
var bookings=db.AdvertisingRequests.AsNoTracking().Where(r=>r.Status==1&&r.StartsOn<=now&&r.EndsOn>now&&kinds.Contains(r.Kind)&&r.OrderId.HasValue&&ids.Contains(r.OrderId.Value)&&db.Clients.Any(c=>c.Id==r.ClientId&&!c.DeleteState&&c.User.State==true)).OrderBy(r=>(r.Id%1000003L)*seed%2147483647L).Take(500).ToList();
var selected=bookings.OrderBy(r=>(r.Id+tick)%Math.Max(1,bookings.Count)).GroupBy(r=>r.ClientId).SelectMany(g=>g.Take(2)).Select(r=>r.OrderId.Value).Distinct().Take(2).ToList();
var cards=eligible.Where(o=>selected.Contains(o.Id)).Select(PropertyCardQuery.Select(now)).ToList();foreach(var card in cards)card.IsSponsored=true;
return selected.Select(id=>cards.FirstOrDefault(c=>c.Id==id)).Where(c=>c!=null).ToList();
}
}}
