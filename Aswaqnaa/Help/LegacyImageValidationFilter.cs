using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace Aswaqnaa.Help
{
    // New listing/profile/document flows already validate using their dedicated services.
    public class LegacyImageValidationFilter : IAsyncActionFilter
    {
        readonly ListingImageStorage storage;
        public LegacyImageValidationFilter(ListingImageStorage storage){this.storage=storage;}
        public async Task OnActionExecutionAsync(ActionExecutingContext context,ActionExecutionDelegate next)
        {
            context.ActionDescriptor.RouteValues.TryGetValue("controller",out var controller);
            context.ActionDescriptor.RouteValues.TryGetValue("action",out var action);
            var request=context.HttpContext.Request;
            if(request.HasFormContentType && controller!="Order" && controller!="User" && controller!="ClientDocument" && !(controller=="Login" && action=="CreatNewClient"))
            {
                var form=await request.ReadFormAsync();
                if(form.Keys.Any(k=>k.EndsWith("ExistingImagePath",StringComparison.OrdinalIgnoreCase) && form[k].Any(value=>value!=Path.GetFileName(value))))
                {context.Result=new BadRequestObjectResult(new{Message=AswaqnaDAL.Resources.ValidationMessages.PackageImageInvalid});return;}
                if(form.Files.Any(f=>f.FileName!=Path.GetFileName(f.FileName.Replace('\\','/')))){context.Result=new BadRequestResult();return;}
                try{storage.Validate(form.Files);}catch(System.ComponentModel.DataAnnotations.ValidationException ex){context.Result=new BadRequestObjectResult(new{Message=ex.Message});return;}
            }
            await next();
        }
    }
}
