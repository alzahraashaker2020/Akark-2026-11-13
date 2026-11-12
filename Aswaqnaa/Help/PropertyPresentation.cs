using System;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;
using AswaqnaDAL.Models;
namespace Aswaqnaa.Help
{
    public static class PropertyPresentation
    {
        public static string Phone(string value)
        {
            if(string.IsNullOrWhiteSpace(value))return null;
            var source=value.Trim();var text="";
            foreach(var c in source)
            {
                if(char.IsDigit(c)){var n=char.GetNumericValue(c);if(n<0 || n>9)return null;text+=((int)n).ToString(CultureInfo.InvariantCulture);}
                else if(c!='+' && c!=' ' && c!='-' && c!='(' && c!=')')return null;
            }
            if(text.StartsWith("00"))text=text.Substring(2);
            else if(text.Length==11 && text.StartsWith("01"))text="20"+text.Substring(1);
            else if(!source.StartsWith("+") && !text.StartsWith("20"))return null;
            return text.Length>=10 && text.Length<=15 && text[0]!='0'?text:null;
        }
        public static string Fact(IEnumerable<FaildsOrder> fields,string kind)
        {
            var aliases=kind=="area"?new[]{"المساحة","مساحة","المساحه","المساحة بالمتر","area","size"}:
                kind=="bed"?new[]{"عدد الغرف","غرف النوم","عدد غرف النوم","bedrooms","rooms"}:
                new[]{"عدد الحمامات","الحمامات","حمامات","bathrooms","baths"};
            foreach(var f in fields??Enumerable.Empty<FaildsOrder>())
            {
                var name=f.ProductFields?.Field?.Name?.Trim().ToLowerInvariant();
                if(!aliases.Contains(name) || string.IsNullOrWhiteSpace(f.QtyFailds))continue;
                return f.QtyFailds.Trim().Length<=24?f.QtyFailds.Trim():null;
            }
            return null;
        }
    }
}
