using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using AswaqnaDAL.Models;
using AswaqnaBLL.Repository;
namespace Aswaqnaa.Help {
public class AdvertisingRenewalWorker:BackgroundService {
readonly IServiceScopeFactory scopes;readonly ILogger<AdvertisingRenewalWorker> logger;
public AdvertisingRenewalWorker(IServiceScopeFactory scopes,ILogger<AdvertisingRenewalWorker> logger){this.scopes=scopes;this.logger=logger;}
protected override async Task ExecuteAsync(CancellationToken token){while(!token.IsCancellationRequested){try{using var scope=scopes.CreateScope();var db=scope.ServiceProvider.GetRequiredService<AswaknaContext>();var now=DateTime.UtcNow;var ids=await db.AdvertisingRequests.Where(r=>r.Kind=="repost"&&r.Status==1&&r.StartsOn<=now&&r.EndsOn>now&&(r.LastRenewedOn==null||r.LastRenewedOn<now.Date)).Select(r=>r.Id).Take(100).ToListAsync(token);foreach(var id in ids){using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable,token);var row=await db.AdvertisingRequests.FirstAsync(r=>r.Id==id,token);if(row.Status!=1||row.LastRenewedOn>=now.Date){await tx.RollbackAsync(token);continue;}var repo=new ClientSubscriptionRepository(db);var client=await db.Clients.FirstOrDefaultAsync(c=>c.Id==row.ClientId&&!c.DeleteState&&c.User.State==true,token);var listing=row.OrderId.HasValue?await db.Orders.FirstOrDefaultAsync(o=>o.Id==row.OrderId&&o.State&&o.ClientId==row.ClientId,token):null;
if(client!=null&&listing!=null&&repo.Effective(client.Id,now).CanPublish){repo.LockClient(client.Id);if(listing.DateOut>=now.Date){listing.DateIn=now.Date;listing.UpdatedOn=now;listing.UpdatedByUserId=client.UserId;}else{try{repo.Republish(listing.Id,client.UserId.Value,now);}catch(System.ComponentModel.DataAnnotations.ValidationException){row.LastRenewedOn=now;await db.SaveChangesAsync(token);await tx.CommitAsync(token);continue;}}row.LastRenewedOn=now;await db.SaveChangesAsync(token);await tx.CommitAsync(token);}else {row.LastRenewedOn=now;await db.SaveChangesAsync(token);await tx.CommitAsync(token);}}}catch(Exception ex)when(!token.IsCancellationRequested){logger.LogError(ex,"Scheduled advertising renewal failed; retrying later.");}await Task.Delay(TimeSpan.FromMinutes(5),token);}}
}}
