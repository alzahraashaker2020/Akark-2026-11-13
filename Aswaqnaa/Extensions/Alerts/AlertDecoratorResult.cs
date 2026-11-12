using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace Aswaqnaa.Extensions.Alerts
{
    internal class AlertDecoratorResult : IActionResult
    {
        private IActionResult result;
        private string type;
        private string title;
        private string body;

        public AlertDecoratorResult(IActionResult result, string type, string title, string body)
        {
            this.result = result;
            this.type = type;
            this.title = title;
            this.body = body;
        }

        public async Task ExecuteResultAsync(ActionContext context)
        {
            var factory = context.HttpContext.RequestServices.GetService<ITempDataDictionaryFactory>();

            var tempData = factory.GetTempData(context.HttpContext);
            tempData["_alert.type"] = type;
            tempData["_alert.title"] = title;
            tempData["_alert.body"] = body;

            await result.ExecuteResultAsync(context);
        }
    }
}