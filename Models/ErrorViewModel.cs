using System;

namespace BgFitStore.Models
{
    // Standard ASP.NET Core Error Model
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}