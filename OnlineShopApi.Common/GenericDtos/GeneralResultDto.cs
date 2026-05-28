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
        public string? UserId { get; set; }

        public AuthenticationResultDto OperationFailed(string message = "Error")
        {
            IsSuccess = false;
            Message = message;
            return this;
        }

        public AuthenticationResultDto OperationSuccessful(string accessToken, string userId, string message = "Ok")
        {
            IsSuccess = true;
            Message = message;
            AccessToken = accessToken;
            UserId = userId;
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

        public GenericResultDto<Type> OperationSuccessful(Type model, string message = "Ok")
        {
            IsSuccess = true;
            Message = message;
            this.Model = model;
            return this;
        }
    }
}
