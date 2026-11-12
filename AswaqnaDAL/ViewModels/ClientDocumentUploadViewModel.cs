using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using Microsoft.AspNetCore.Http;

namespace AswaqnaDAL.ViewModels
{
    public class ClientDocumentUploadViewModel
    {
        public int ClientTypeDocumentId { get; set; }
        [Display(Name = nameof(Labels.ExpiryDate), ResourceType = typeof(Labels))]
        [DataType(DataType.Date)]
        public DateTime? ExpiryDate { get; set; }
        [Display(Name = nameof(Labels.DocumentFiles), ResourceType = typeof(Labels))]
        public List<IFormFile> Files { get; set; } = new List<IFormFile>();
        public ClientTypeDocument Requirement { get; set; }
    }
}
