using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using SkiaSharp;
namespace Aswaqnaa.Areas.Admin.Controllers {
public partial class AdvertisingController {
[Authorize(Roles="Admin"),HttpPost,ValidateAntiForgeryToken,RequestSizeLimit(6291456)]
public async Task<IActionResult> Upload(int id,IFormFile image,[FromServices]IWebHostEnvironment host){
var row=db.AdvertisingRequests.Find(id);if(row==null||!new[]{"bannerhome","bannerarea","project","projectpage"}.Contains(row.Kind)||image==null||image.Length<=0||image.Length>5242880)return BadRequest();
using var data=new MemoryStream();await image.CopyToAsync(data);data.Position=0;
using var codec=SKCodec.Create(data);if(codec==null||codec.Info.Width>10000||codec.Info.Height>10000||(long)codec.Info.Width*codec.Info.Height>20000000)return BadRequest();
using var bitmap=SKBitmap.Decode(codec);if(bitmap==null)return BadRequest();using var picture=SKImage.FromBitmap(bitmap);using var output=picture.Encode(SKEncodedImageFormat.Png,90);
var dir=Path.Combine(host.WebRootPath,"images","campaigns");Directory.CreateDirectory(dir);var name=Guid.NewGuid().ToString("N")+".png";var target=Path.Combine(dir,name);await System.IO.File.WriteAllBytesAsync(target,output.ToArray());
try{row.ImageName=name;db.SaveChanges();}catch{System.IO.File.Delete(target);throw;}return RedirectToAction(nameof(Index));}
[HttpPost,ValidateAntiForgeryToken,RequestSizeLimit(65536)]
public async Task<IActionResult> LinkUnits(int id,IFormFile csv){var row=Rows().FirstOrDefault(r=>r.Id==id&&(r.Kind=="project"||r.Kind=="projectpage"));if(row==null||csv==null||csv.Length>32768)return BadRequest();
using var reader=new StreamReader(csv.OpenReadStream());var text=await reader.ReadToEndAsync();var lines=text.Split(new[]{'\r','\n',',',';'},StringSplitOptions.RemoveEmptyEntries);if(lines.Length==0||lines.Length>300)return BadRequest();
if(lines.Any(s=>!int.TryParse(s.Trim(),out var n)||n<1))return BadRequest();var ids=lines.Select(s=>int.Parse(s.Trim())).Distinct().ToList();
var owner=db.Clients.Where(c=>c.Id==row.ClientId).Select(c=>c.UserId).Single();if(db.Orders.Count(o=>ids.Contains(o.Id)&&(o.ClientId==row.ClientId||(o.ClientId==null&&o.User_Id==owner)))!=ids.Count)return BadRequest();
using var tx=db.Database.BeginTransaction();db.ProjectUnits.RemoveRange(db.ProjectUnits.Where(u=>u.AdvertisingRequestId==id));db.SaveChanges();db.ProjectUnits.AddRange(ids.Select(n=>new ProjectUnit{AdvertisingRequestId=id,OrderId=n}));db.SaveChanges();tx.Commit();return RedirectToAction(nameof(Index));}
}}
