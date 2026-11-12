using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Resources;
namespace AswaqnaDAL.ViewModels
{
 public class AdministrationViewModel
 {
  public int Id {get;set;}
  public string Version {get;set;}
  [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired)),StringLength(50,MinimumLength=3,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalNameLength))]
  public string UserName {get;set;}
  [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired)),EmailAddress(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalEmailInvalid))]
  public string Email {get;set;}
  [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired))]
  public string Phone {get;set;}
  public int RoleId {get;set;}=4;
  public bool State {get;set;}=true;
  [StringLength(100,MinimumLength=8,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalPasswordLength))]
  public string Password {get;set;}
  [Compare(nameof(Password),ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalPasswordMismatch))]
  public string ConfirmPassword {get;set;}
  public List<string> Permissions {get;set;}=new();
 }
}