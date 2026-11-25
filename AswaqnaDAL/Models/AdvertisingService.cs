using AswaqnaDAL.Resources;
using System;
using System.ComponentModel.DataAnnotations;
namespace AswaqnaDAL.Models {
public class AdvertisingService {
public int Id {get;set;}
[Required(ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid)),StringLength(100,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public string Name {get;set;}
[Required(ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid)),StringLength(100,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public string NameEn {get;set;}
[Required(ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid)),StringLength(1000,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public string Description {get;set;}
[Required(ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid)),StringLength(1000,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public string DescriptionEn {get;set;}
[Required(ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid)),StringLength(20,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public string Kind {get;set;}
[Range(0,100000000,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public decimal Price {get;set;}
[Range(1,365,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public int DurationDays {get;set;}
public bool PricePerArea {get;set;}
public bool State {get;set;}=true;
}
public class ProjectUnit {public int Id {get;set;} public int AdvertisingRequestId {get;set;} public int OrderId {get;set;}}
public class AdvertisingRequestArea { public int Id {get;set;} public int RequestId {get;set;} public int AreaId {get;set;} }
public class AdvertisingRequest {
public bool PricePerArea {get;set;} public decimal? UnitPrice {get;set;}
public System.Collections.Generic.ICollection<AdvertisingRequestArea> TargetAreas {get;set;}=new System.Collections.Generic.List<AdvertisingRequestArea>();
public int Id {get;set;} public int ClientId {get;set;} public int RequestedByUserId {get;set;}
public int ServiceId {get;set;} public int? OrderId {get;set;} public int? AreaId {get;set;}
[Required(ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid)),StringLength(100,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public string ServiceName {get;set;}
[Required(ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid)),StringLength(100,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public string ServiceNameEn {get;set;}
[Required(ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid)),StringLength(20,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public string Kind {get;set;}
public decimal Price {get;set;} public int DurationDays {get;set;}
public DateTime StartsOn {get;set;} public DateTime EndsOn {get;set;} public DateTime CreatedOn {get;set;}
public int Status {get;set;}
[StringLength(2000,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public string Brief {get;set;}
[StringLength(1000,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public string ReviewNote {get;set;}
public int? ReviewedByUserId {get;set;}public DateTime? ReviewedOn {get;set;}
public DateTime? LastRenewedOn {get;set;}
[StringLength(100,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public string ImageName {get;set;}
public int? ActivatedByUserId {get;set;} public DateTime? ActivatedOn {get;set;}
[StringLength(1000)]public string PaymentReference {get;set;}
[Timestamp]public byte[] RowVersion {get;set;}
}}
