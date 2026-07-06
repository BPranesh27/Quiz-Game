using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VaastuHomes.DTO.Common
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T Result { get; set; }

        public ApiResponse(bool isSuccess, string message, T result = default)
        {
            IsSuccess = isSuccess;
            Message = message;
            Result = result;
        }
    }
}
