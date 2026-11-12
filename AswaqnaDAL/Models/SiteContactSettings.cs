using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AswaqnaDAL.Resources;
namespace AswaqnaDAL.Models
{
 public class SiteContactSettings
 {
  [DatabaseGenerated(DatabaseGeneratedOption.None)] public int Id {get;set;}
  [Display(Name=nameof(Labels.ContactEmail),ResourceType=typeof(Labels))]
  [StringLength(200,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.ContactValueInvalid))]
  [EmailAddress(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.ContactEmailInvalid))]
  public string Email {get;set;}="info@betterfuture-eg.com";
  [Display(Name=nameof(Labels.ContactWhatsApp),ResourceType=typeof(Labels))]
  [StringLength(32,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.ContactValueInvalid))]
  public string WhatsAppNumber {get;set;}
  [StringLength(1000,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.ContactValueInvalid))] public string FacebookUrl {get;set;}
  [StringLength(1000,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.ContactValueInvalid))] public string InstagramUrl {get;set;}
  [StringLength(1000,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.ContactValueInvalid))] public string TikTokUrl {get;set;}
  [StringLength(1000,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.ContactValueInvalid))] public string YouTubeUrl {get;set;}
  [StringLength(1000,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.ContactValueInvalid))] public string LinkedInUrl {get;set;}
  [StringLength(1000,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.ContactValueInvalid))] public string XUrl {get;set;}
  [Display(Name=nameof(Labels.ContactShowFooter),ResourceType=typeof(Labels))] public bool State {get;set;}=true;
  [Timestamp] public byte[] RowVersion {get;set;}
  public DateTime UpdatedOn {get;set;}
  public int? UpdatedByUserId {get;set;}
 }
}
