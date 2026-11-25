using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;
using Microsoft.VisualBasic.FileIO;
using Microsoft.AspNetCore.Mvc;
using AswaqnaDAL.Models;
using AswaqnaBLL.Repository;
using Microsoft.AspNetCore.Http;
namespace Aswaqnaa.Areas.Admin.Controllers {
public partial class AdvertisingController {
[HttpPost,ValidateAntiForgeryToken,RequestSizeLimit(2097152)]
public IActionResult ImportUnits(int id,IFormFile csv){var request=Rows().FirstOrDefault(r=>r.Id==id&&(r.Kind=="project"||r.Kind=="projectpage"));if(request==null||csv==null||csv.Length<=0||csv.Length>1048576)return BadRequest(AswaqnaDAL.Resources.Labels.ServiceInvalid);
var now=DateTime.UtcNow;var allowed=db.CLientFeatureSubscriptions.Any(s=>s.CLientID==request.ClientId&&s.IsManaged&&s.IsActive&&s.ProjectLimit>0&&s.EndDate>now);var owner=db.Clients.Where(c=>c.Id==request.ClientId&&!c.DeleteState&&c.User.State==true).Select(c=>c.UserId).FirstOrDefault();if(!allowed||!owner.HasValue)return Forbid();
using var tx=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable):null;var subscriptions=new ClientSubscriptionRepository(db);subscriptions.LockClient(request.ClientId);
try{using var parser=new TextFieldParser(csv.OpenReadStream(),new UTF8Encoding(false,true));parser.TextFieldType=FieldType.Delimited;parser.SetDelimiters(",");parser.HasFieldsEnclosedInQuotes=true;var header=parser.ReadFields();var expected=new[]{"Title","Description","ProductId","AreaId","TypeId","Price"};if(header==null||!header.Select(s=>s.Trim().Trim('\uFEFF')).SequenceEqual(expected,StringComparer.OrdinalIgnoreCase))return BadRequest(AswaqnaDAL.Resources.Labels.ServiceInvalid);
var count=0;while(!parser.EndOfData){var row=parser.ReadFields();if(row==null||row.All(string.IsNullOrWhiteSpace))continue;if(++count>300||row.Length!=6)return BadRequest(AswaqnaDAL.Resources.Labels.ServiceInvalid);var title=row[0].Trim();var description=row[1].Trim();if(title.Length<3||title.Length>150||description.Length<3||description.Length>4000||!int.TryParse(row[2],out var product)||!int.TryParse(row[3],out var area)||!int.TryParse(row[4],out var purpose)||!double.TryParse(row[5],NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out var price)||!double.IsFinite(price)||price<0||price>1000000000000)return BadRequest(AswaqnaDAL.Resources.Labels.ServiceInvalid);
if(!db.ProductsOrServices.Any(p=>p.Id==product)||!db.Areaes.Any(a=>a.Id==area)||!db.TypeOfOrders.Any(t=>t.Id==purpose))return BadRequest(AswaqnaDAL.Resources.Labels.ServiceInvalid);
var listing=db.Orders.FirstOrDefault(o=>o.ClientId==request.ClientId&&o.Title==title&&o.Description==description&&o.Product_Id==product&&o.Area_Id==area&&o.Type_Id==purpose&&o.Value==price);
if(listing==null){listing=new Orders{ClientId=request.ClientId,User_Id=owner.Value,Title=title,Description=description,Product_Id=product,Area_Id=area,Type_Id=purpose,Value=price,State=false,CreatedByUserId=UserId,CreatedOn=now,UpdatedOn=now,Latute=0,Longute=0};subscriptions.PrepareListing(listing,true,now);db.Orders.Add(listing);db.SaveChanges();}
if(!db.ProjectUnits.Any(u=>u.AdvertisingRequestId==id&&u.OrderId==listing.Id)){if(db.ProjectUnits.Count(u=>u.AdvertisingRequestId==id)>=300)return BadRequest(AswaqnaDAL.Resources.Labels.ServiceInvalid);db.ProjectUnits.Add(new ProjectUnit{AdvertisingRequestId=id,OrderId=listing.Id});db.SaveChanges();}}
if(count==0)return BadRequest(AswaqnaDAL.Resources.Labels.ServiceInvalid);tx?.Commit();return RedirectToAction(nameof(Index));}catch(DecoderFallbackException){return BadRequest(AswaqnaDAL.Resources.Labels.ServiceInvalid);}catch(MalformedLineException){return BadRequest(AswaqnaDAL.Resources.Labels.ServiceInvalid);}}
}}
