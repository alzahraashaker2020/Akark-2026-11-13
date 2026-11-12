using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using AswaqnaDAL.Security;
namespace Aswaqnaa.Help
{
 public class MobileNumberBinderProvider:IModelBinderProvider
 {
  public IModelBinder GetBinder(ModelBinderProviderContext c)=>c.Metadata.ModelType==typeof(string)&&c.Metadata.PropertyName=="Phone"?new MobileNumberBinder():null;
 }
 public class MobileNumberBinder:IModelBinder
 {
  public Task BindModelAsync(ModelBindingContext c){var value=c.ValueProvider.GetValue(c.ModelName);if(value==ValueProviderResult.None)return Task.CompletedTask;c.ModelState.SetModelValue(c.ModelName,value);var raw=value.FirstValue;c.Result=ModelBindingResult.Success(PhoneLogin.Normalize(raw)??raw);return Task.CompletedTask;}
 }
}