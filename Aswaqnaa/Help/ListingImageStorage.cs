using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using AswaqnaDAL.Resources;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Aswaqnaa.Help
{
    public class ListingImageStorage
    {
        private readonly string folder;
        private readonly PropertyThumbnailStorage thumbnails;
        public ListingImageStorage(IWebHostEnvironment environment,IConfiguration configuration)
        {folder=Path.GetFullPath(configuration["ListingImages:StoragePath"]??Path.Combine(environment.WebRootPath,"images"));thumbnails=new PropertyThumbnailStorage(environment,configuration);}
        public void Validate(IEnumerable<IFormFile> files)
        {
            foreach(var file in files)
            {
                if(file.Length<=0 || file.Length>5L*1024*1024)throw new ValidationException(ValidationMessages.PackageImageInvalid);
                var extension=Path.GetExtension(file.FileName).ToLowerInvariant();
                using var stream=file.OpenReadStream();var header=new byte[12];var count=stream.Read(header,0,header.Length);
                var jpeg=count>=3 && header[0]==255 && header[1]==216 && header[2]==255;
                var png=count>=8 && header.Take(8).SequenceEqual(new byte[]{137,80,78,71,13,10,26,10});
                var webp=count>=12 && System.Text.Encoding.ASCII.GetString(header,0,4)=="RIFF" && System.Text.Encoding.ASCII.GetString(header,8,4)=="WEBP";
                if(!((extension==".jpg" || extension==".jpeg")&&jpeg || extension==".png"&&png || extension==".webp"&&webp))throw new ValidationException(ValidationMessages.PackageImageInvalid);
            }
        }
        public string Save(IFormFile file)
        {
            Directory.CreateDirectory(folder);var name=Guid.NewGuid().ToString("N")+Path.GetExtension(file.FileName).ToLowerInvariant();
            try{using(var output=new FileStream(Path.Combine(folder,name),FileMode.CreateNew))file.CopyTo(output);thumbnails.Get(name);return name;}
            catch{Delete(new[]{name});throw;}
        }
        public void Delete(IEnumerable<string> names)
        {
            foreach(var name in names.Where(n=>!string.IsNullOrEmpty(n)))
            {if(name!=Path.GetFileName(name))continue;try{thumbnails.Forget(name);File.Delete(Path.Combine(folder,name));}catch(IOException){}catch(UnauthorizedAccessException){}}
        }
    }
}
