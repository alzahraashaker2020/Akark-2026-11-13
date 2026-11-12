using System;
using System.Security.Cryptography;
using System.Text;
using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Identity;
namespace AswaqnaDAL.Security
{
    public static class AccountSecurity
    {
        // Compatibility columns stay non-null for the legacy schema but contain no credential.
        public const string ClearedPassword = "!hashed";
        public static void SetPassword(AppUsers user,string password)
        {
            if(string.IsNullOrEmpty(password))throw new ArgumentException("A password is required.");
            user.PasswordHash=new PasswordHasher<AppUsers>().HashPassword(user,password);
            user.Password=ClearedPassword;user.ConfirmPassword=null;
        }
        public static bool Verify(AppUsers user,string password)
        {
            if(user==null || string.IsNullOrEmpty(password))return false;
            if(!string.IsNullOrEmpty(user.PasswordHash))
            {
                try{return new PasswordHasher<AppUsers>().VerifyHashedPassword(user,user.PasswordHash,password)!=PasswordVerificationResult.Failed;}
                catch(FormatException){return false;}
                catch(ArgumentException){return false;}
            }
            if(string.IsNullOrEmpty(user.Password) || user.Password==ClearedPassword)return false;
            return CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(user.Password)),SHA256.HashData(Encoding.UTF8.GetBytes(password)));
        }
    }
}
