using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutoriumBD.Core.Wrappers
{
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public object? Data { get; set; }
        public string TraceId { get; set; }
        public DateTime Timestamp { get; set; }

        private ApiResponse(bool success, object? data, string? message)
        {
            Success = success;
            Data = data;
            Message = message;
            TraceId = Guid.NewGuid().ToString();
            Timestamp = DateTime.UtcNow;
        }

        public static ApiResponse Ok(object? data = null, string? message = null)
            => new ApiResponse(true, data, message);

        public static ApiResponse Error(string? message, object? data = null)
            => new ApiResponse(false, data, message);

        public static ApiResponse Fail(string? message, object? data = null)
            => new ApiResponse(false, data, message);
    }
}

