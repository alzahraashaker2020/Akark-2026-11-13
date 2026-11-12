using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
namespace Aswaqnaa.Help
{
    public class GuestInterestAccess
    {
        const string CookieName=".Akarak.GuestInterest";
        readonly IDataProtector protector;
        readonly IMemoryCache cache;
        public GuestInterestAccess(IDataProtectionProvider protection,IMemoryCache cache){protector=protection.CreateProtector("Akarak.GuestInterest.Form.v1");this.cache=cache;}
        public string Visitor(HttpContext context,bool create=false)
        {
            var secret=context.Request.Cookies[CookieName];
            if(secret==null || !Regex.IsMatch(secret,@"\A[A-F0-9]{64}\z"))
            {
                if(!create)return null;
                var random=new byte[32];using(var generator=RandomNumberGenerator.Create())generator.GetBytes(random);secret=BitConverter.ToString(random).Replace("-","");
                context.Response.Cookies.Append(CookieName,secret,new CookieOptions{HttpOnly=true,IsEssential=true,Secure=context.Request.IsHttps,SameSite=SameSiteMode.Lax,Expires=DateTimeOffset.UtcNow.AddDays(30),Path="/"});
            }
            return Hash(secret);
        }
        public string Form(int orderId,string visitorHash)=>protector.Protect(orderId+"|"+visitorHash+"|"+DateTime.UtcNow.Ticks);
        public bool ValidForm(int orderId,string hash,string proof)
        {
            if(hash==null || string.IsNullOrEmpty(proof))return false;
            try{var bits=protector.Unprotect(proof).Split('|');return bits.Length==3 && bits[0]==orderId.ToString() && bits[1]==hash && long.TryParse(bits[2],out var ticks) && ticks<=DateTime.UtcNow.Ticks && ticks>DateTime.UtcNow.AddHours(-2).Ticks;}catch(Exception ex) when(ex is CryptographicException || ex is FormatException || ex is ArgumentException){return false;}
        }
        sealed class Counter{public int Count;}
        public bool AllowSubmission(HttpContext context,string visitorHash)
        {
            // Bounded, expiring in-memory counters; no raw IP/contact data is stored in a permanent log.
            return Count("guest-browser-"+visitorHash,5,TimeSpan.FromMinutes(10)) && Count("guest-network-"+Hash(context.Connection.RemoteIpAddress?.ToString()??"unknown"),20,TimeSpan.FromMinutes(10));
        }
        bool Count(string key,int limit,TimeSpan window)
        {Counter counter;lock(cache){if(!cache.TryGetValue(key,out counter)){counter=new Counter();cache.Set(key,counter,new MemoryCacheEntryOptions{AbsoluteExpirationRelativeToNow=window});}}lock(counter){if(counter.Count>=limit)return false;counter.Count++;return true;}}
        static string Hash(string text){using var hash=SHA256.Create();return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-","");}
    }
}
