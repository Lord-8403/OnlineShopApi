using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Common.GenericDtos
{
    public class GenericResultDto
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }

        public GenericResultDto OperationFailed(string message = "Error")
        {
            IsSuccess = false;
            Message = message;
            return this;
        }

        public GenericResultDto OperationSuccessful(string message = "Ok")
        {
            IsSuccess = true;
            Message = message;
            return this;
        }
    }

    public class AuthenticationResultDto
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public string? AccessToken { get; set; }

        public AuthenticationResultDto OperationFailed(string accessToken, string message = "Error")
        {
            IsSuccess = false;
            Message = message;
            AccessToken = accessToken;
            return this;
        }

        public AuthenticationResultDto OperationSuccessful(string accessToken, string message = "Ok")
        {
            IsSuccess = true;
            Message = message;
            AccessToken = accessToken;
            return this;
        }
    }

    public class GenericResultDto<Type>
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public Type? Model { get; set; }
        public GenericResultDto<Type> OperationFailed(string message = "Error")
        {
            IsSuccess = false;
            Message = message;
            return this;
        }

        public GenericResultDto<Type> OperationSuccessful(Type Model, string message = "Ok")
        {
            IsSuccess = true;
            Message = message;
            this.Model = Model;
            return this;
        }
    }
}
