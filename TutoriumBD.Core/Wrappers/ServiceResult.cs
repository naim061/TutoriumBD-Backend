using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutoriumBD.Core.Wrappers
{
    public class ServiceResult<T>
    {
        public T? Data { get; set; }
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; } = 200;
        public bool Success => StatusCode >= 200 && StatusCode < 300;

        public static ServiceResult<T> Ok(T data, string message = "Success") =>
            new ServiceResult<T> { Data = data, Message = message, StatusCode = 200 };

        public static ServiceResult<T> Created(T data, string message = "Created") =>
            new ServiceResult<T> { Data = data, Message = message, StatusCode = 201 };

        public static ServiceResult<T> Fail(string message, int statusCode = 400) =>
            new ServiceResult<T> { Message = message, StatusCode = statusCode };
    }
}
