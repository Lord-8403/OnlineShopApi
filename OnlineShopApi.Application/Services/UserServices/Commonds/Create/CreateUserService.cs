using Microsoft.AspNetCore.Identity;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.UserServices.Commands.Create;
using OnlineShopApi.Common.Security;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.UserServices.Commonds.Create
{
    public class CreateUserService : ICreateUserService
    {
        private readonly IMainContext _mainContext;
        private readonly IPasswordHasher _passwordHasher;

        public CreateUserService(IMainContext mainContext, IPasswordHasher passwordHasher)
        {
            _mainContext = mainContext;
            _passwordHasher = passwordHasher;
        }

        public GenericResultDto CreateUser(CreateUserInputDto input)
        {
            var operationResult = new GenericResultDto();

            var userEmailExist = _mainContext.Users.SingleOrDefault(s => s.Email == input.Email && !s.IsDeleted);
            var userNameExist = _mainContext.Users.SingleOrDefault(s => s.Name == input.Name && !s.IsDeleted);
            var userPhoneExist = _mainContext.Users.SingleOrDefault(s => s.Phone == input.Phone && !s.IsDeleted);

            var roleExist = _mainContext.Roles.SingleOrDefault(p => p.Id == input.RoleId);

            if (userEmailExist is not null)
            {
                return operationResult.OperationFailed("Email already is exist!!");
            }

            if (userNameExist is not null)
            {
                return operationResult.OperationFailed("UserName is already exist!!");
            }

            if (userPhoneExist is not null)
            {
                return operationResult.OperationFailed("Phone is already exist!!");
            }

            if (roleExist is null)
            {
                return operationResult.OperationFailed("چنین نقشی موجود نیست");
            }

            var hash = _passwordHasher.HashPassword(input.Password);

            var newUser = new User
            {
                Name = input.Name,
                Password = hash,
                Email = input.Email,
                Phone = input.Phone,
                Role = roleExist.RoleName,
            };

            var newUserInRole = new UserInRole
            {
                UserId = newUser.Id,
                RoleId = roleExist.Id
            };

            _mainContext.UserInRoles.Add(newUserInRole);
            _mainContext.Users.Add(newUser);
            _mainContext.SaveChanges();

            return operationResult.OperationSuccessful("کاربر اضافه شد.");
        }
    }
}
