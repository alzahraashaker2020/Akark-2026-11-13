using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
namespace Aswaqnaa.Help
{
    public class LoginAttemptGuard
    {
        readonly IMemoryCache cache;
        sealed class Counter{public int Value;}
        public LoginAttemptGuard(IMemoryCache cache){this.cache=cache;}
        string Key(string prefix,string value)=>prefix+Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value??"")));
        string Network(HttpContext context)=>Key("login-ip:",context.Connection.RemoteIpAddress?.ToString()??"unknown");
        string Account(string name)=>Key("login-account:",name?.Trim().ToUpperInvariant());
        int Read(string key){lock(cache){return cache.TryGetValue(key,out Counter value)?value.Value:0;}}
        void Increment(string key){lock(cache){if(!cache.TryGetValue(key,out Counter value)){value=new Counter();cache.Set(key,value,TimeSpan.FromMinutes(10));}value.Value++;}}
        public bool Allowed(HttpContext context,string name)=>Read(Network(context))<50 && Read(Account(name))<10;
        public void Failed(HttpContext context,string name){Increment(Network(context));Increment(Account(name));}
    }
}
