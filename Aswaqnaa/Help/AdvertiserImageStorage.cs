using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using AswaqnaDAL.Resources;
using SkiaSharp;
namespace Aswaqnaa.Help
{
    public class AdvertiserImageStorage
    {
        readonly ListingImageStorage images;
        public AdvertiserImageStorage(ListingImageStorage images) { this.images = images; }
        public void Validate(IFormFile file)
        {
            if(file == null) return;
            images.Validate(new[] { file });
            using var input = file.OpenReadStream();
            using var codec = SKCodec.Create(input);
            if(codec == null || codec.Info.Width <= 0 || codec.Info.Height <= 0 || codec.Info.Width > 10000 || codec.Info.Height > 10000 || (long)codec.Info.Width * codec.Info.Height > 20000000)
                throw new ValidationException(ValidationMessages.PackageImageInvalid);
            using var bitmap = SKBitmap.Decode(codec);
            if(bitmap == null) throw new ValidationException(ValidationMessages.PackageImageInvalid);
        }
        public string Save(IFormFile file) { Validate(file); return images.Save(file); }
        public void Delete(IEnumerable<string> names) => images.Delete(names);
    }
}
