using System;
using System.IO;
using System.Linq;
using System.Threading;
using SkiaSharp;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
namespace Aswaqnaa.Help
{
    public class PropertyThumbnailStorage
    {
        readonly string root;static readonly SemaphoreSlim Gate=new(2,2);
        public PropertyThumbnailStorage(IWebHostEnvironment env,IConfiguration config){root=Path.GetFullPath(config["ListingImages:StoragePath"]??Path.Combine(env.WebRootPath,"images"));}
        public string Original(string name)
        {
            if(string.IsNullOrWhiteSpace(name) || name.Length>240 || name!=Path.GetFileName(name) || name.IndexOfAny(new[]{'/','\\',':','\0'})>=0 || !new[]{".jpg",".jpeg",".png",".webp"}.Contains(Path.GetExtension(name).ToLowerInvariant()))return null;
            var file=Path.Combine(root,name);return File.Exists(file)?file:null;
        }
        public void Forget(string name)
        {
            var file=Original(name);if(file==null)return;try{var info=new FileInfo(file);var key=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(name+":"+info.Length+":"+info.LastWriteTimeUtc.Ticks+":640")));File.Delete(Path.Combine(root,"thumbnails","v1",key+".webp"));}catch(IOException){}catch(UnauthorizedAccessException){}
        }
        public string Get(string name,int edge=640)
        {
            var original=Original(name);if(original==null)return null;
            var source=new FileInfo(original);if(source.Length>5L*1024*1024)return null;
            var folder=Path.Combine(root,"thumbnails","v1");
            var key=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(name+":"+source.Length+":"+source.LastWriteTimeUtc.Ticks+":"+edge)));
            var target=Path.Combine(folder,key+".webp");if(File.Exists(target))return target;
            if(!Gate.Wait(0))return null;
            string temp=null;
            try
            {
                if(File.Exists(target))return target;
                using var input=File.OpenRead(original);using var codec=SKCodec.Create(input);if(codec==null)return null;
                var info=codec.Info;if(info.Width<=0 || info.Height<=0 || info.Width>16000 || info.Height>16000 || (long)info.Width*info.Height>40000000)return null;
                var scale=Math.Min(1f,(float)edge/Math.Max(info.Width,info.Height));var size=codec.GetScaledDimensions(scale);
                using var bitmap=SKBitmap.Decode(codec,new SKImageInfo(size.Width,size.Height));if(bitmap==null)return null;
                var origin=(int)codec.EncodedOrigin;var swap=origin>=5;var ow=swap?bitmap.Height:bitmap.Width;var oh=swap?bitmap.Width:bitmap.Height;
                var ratio=Math.Min(1d,(double)edge/Math.Max(ow,oh));var w=Math.Max(1,(int)Math.Round(ow*ratio));var h=Math.Max(1,(int)Math.Round(oh*ratio));
                using var output=new SKBitmap(w,h);using(var canvas=new SKCanvas(output))
                {
                    float a=1,b=0,c=0,d=1,x=0,y=0;var bw=bitmap.Width;var bh=bitmap.Height;
                    switch(origin){case 2:a=-1;x=bw;break;case 3:a=-1;d=-1;x=bw;y=bh;break;case 4:d=-1;y=bh;break;case 5:a=0;b=1;c=1;d=0;break;case 6:a=0;b=1;c=-1;d=0;x=bh;break;case 7:a=0;b=-1;c=-1;d=0;x=bh;y=bw;break;case 8:a=0;b=-1;c=1;d=0;y=bw;break;}
                    var sx=(float)w/ow;var sy=(float)h/oh;canvas.Clear(SKColors.Transparent);canvas.SetMatrix(new SKMatrix{ScaleX=a*sx,SkewX=c*sx,TransX=x*sx,SkewY=b*sy,ScaleY=d*sy,TransY=y*sy,Persp2=1});
                    using var image=SKImage.FromBitmap(bitmap);canvas.DrawImage(image,0,0,new SKSamplingOptions(SKFilterMode.Linear));
                }
                using var encoded=SKImage.FromBitmap(output);using var data=encoded.Encode(SKEncodedImageFormat.Webp,78);if(data==null)return null;
                Directory.CreateDirectory(folder);temp=target+"."+Guid.NewGuid().ToString("N")+".tmp";using(var file=File.Create(temp))data.SaveTo(file);File.Move(temp,target,true);return target;
            }
            catch(DllNotFoundException){return null;}catch(TypeInitializationException){return null;}catch(IOException){return null;}catch(UnauthorizedAccessException){return null;}catch(ArgumentException){return null;}
            finally{if(temp!=null && File.Exists(temp))try{File.Delete(temp);}catch(IOException){}Gate.Release();}
        }
    }
}
