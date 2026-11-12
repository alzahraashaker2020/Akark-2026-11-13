using System;
using System.Text;
namespace AswaqnaDAL.Security
{
 public static class PhoneLogin
 {
  public static string Normalize(string input)
  {
   if(string.IsNullOrWhiteSpace(input)||input.Length>40)return null;
   var b=new StringBuilder();foreach(var c in input.Trim()){
    if(c>='0'&&c<='9')b.Append(c);else if(c>='٠'&&c<='٩')b.Append((char)('0'+c-'٠'));else if(c>='۰'&&c<='۹')b.Append((char)('0'+c-'۰'));
    else if(c!='+'&&c!=' '&&c!='-'&&c!='('&&c!=')')return null;
   }
   var n=b.ToString();if(n.StartsWith("0020"))n=n.Substring(4);else if(n.StartsWith("20")&&n.Length==12)n=n.Substring(2);
   if(n.Length==10&&n.StartsWith("1"))n="0"+n;
   return n.Length==11&&(n.StartsWith("010")||n.StartsWith("011")||n.StartsWith("012")||n.StartsWith("015"))?n:null;
  }
  public static string Scope(int? role)=>role==3?"user":role==2||role==5?"merchant":null;
 }
}