using AswaqnaDAL.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Models;
namespace AswaqnaDAL.ViewModels {
public class AdvertisingRequestViewModel {
public List<int> AreaIds {get;set;}=new();
public bool UseIncluded {get;set;} public int? AreaId {get;set;} public int ServiceId{get;set;}public int? OrderId{get;set;}public DateTime StartsOn{get;set;}=DateTime.UtcNow.Date;
[StringLength(2000,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public string Brief{get;set;}public decimal QuotedPrice{get;set;}
public List<AdvertisingService> Services{get;set;}=new();public List<Orders> Orders{get;set;}=new();
}}
