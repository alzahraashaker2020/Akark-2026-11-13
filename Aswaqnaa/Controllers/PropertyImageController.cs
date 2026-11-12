using System;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Net.Http.Headers;
using Aswaqnaa.Help;
namespace Aswaqnaa.Controllers
{
    [AllowAnonymous]
    public class PropertyImageController:Controller
    {
        readonly PropertyThumbnailStorage thumbnails;
        public PropertyImageController(PropertyThumbnailStorage thumbnails){this.thumbnails=thumbnails;}
        [HttpGet]
        public IActionResult Thumbnail(string name)
        {
            var original=thumbnails.Original(name);if(original==null)return NotFound();
            var file=thumbnails.Get(name)??original;var info=new FileInfo(file);
            Response.Headers["Cache-Control"]="public,max-age=86400";
            var type=file.EndsWith(".webp",StringComparison.OrdinalIgnoreCase)?"image/webp":file.EndsWith(".png",StringComparison.OrdinalIgnoreCase)?"image/png":"image/jpeg";
            return new PhysicalFileResult(file,type){LastModified=info.LastWriteTimeUtc,EntityTag=new EntityTagHeaderValue("\""+info.Length.ToString("x")+"-"+info.LastWriteTimeUtc.Ticks.ToString("x")+"\"")};
        }
    }
}
