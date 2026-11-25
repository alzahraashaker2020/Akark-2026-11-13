using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
namespace AswaqnaDAL.ViewModels {
public class AdvertisingBatchRequestViewModel {
public List<int> ServiceIds {get;set;}=new(); public List<int> AreaIds {get;set;}=new();
public int? OrderId {get;set;} public bool UseIncluded {get;set;}
public DateTime StartsOn {get;set;}=DateTime.UtcNow.Date;
[StringLength(2000,ErrorMessageResourceType=typeof(Labels),ErrorMessageResourceName=nameof(Labels.ServiceInvalid))]public string Brief {get;set;}
public decimal? QuotedTotal {get;set;}
[ValidateNever]public List<AdvertisingService> Services {get;set;}=new();
[ValidateNever]public List<Orders> Orders {get;set;}=new();
}}
