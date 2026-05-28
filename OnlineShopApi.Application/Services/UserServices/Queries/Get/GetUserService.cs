using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Common.Upload;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.UserServices.Queries.Get
{
    public class GetUserService : IGetUserService
    {
        private readonly IMainContext _mainContext;
        private readonly IGregorianDateToPersian _gregorianDateToPersian;
        //private readonly FileConfiguration _file;
        public GetUserService(IMainContext mainContext,
            IGregorianDateToPersian gregorianDateToPersian)
            // IOptions<FileConfiguration> file)
        {
            _mainContext = mainContext;
            _gregorianDateToPersian = gregorianDateToPersian;
           // _file = file.Value;
        }

        public GenericResultDto<GetUserDto> GetUser(GetUserInputDto input)
        {
            var result = new GenericResultDto<GetUserDto>();

            //var existUser2 = _mainContext.Users.Include(u => u.Asset).SingleOrDefault(p => p.Id == input.UserId && !p.IsDeleted && p.IsActive);
            var existUser = _mainContext.Users.SingleOrDefault(p => p.Id == input.UserId && !p.IsDeleted && p.IsActive);

            var userRole = _mainContext.UserInRoles.SingleOrDefault(uir => uir.UserId == existUser.Id);

            if (existUser == null)
            {
                return result.OperationFailed("کاربر پیدا نشد");
            }

            if (userRole == null)
            {
                return result.OperationFailed(" نقش کاربر پیدا نشد");
            }

            var role = new Role
            {
                Name = existUser.Role,
                Id = userRole.RoleId
            };

            var userDto = new GetUserDto
            {
                Id = existUser.Id,
                Name = existUser.Name,
                Email = existUser.Email,
                Phone = existUser.Phone,
                Role = role,
                //Path = existUser.Asset != null ? _file.ToUri(existUser.Asset.Path) : null,
                CreationTime = _gregorianDateToPersian.ToPersianDateTime(existUser.CreationTime),
                DeletionTime = _gregorianDateToPersian.ToPersianDateTime(existUser.DeletionTime)
            };

            return result.OperationSuccessful(userDto);
        }
    }

    public class GetUserInputDto
    {
        public string UserId { get; set; }
    }

    public class GetUserDto
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? CreationTime { get; set; }
        public string? DeletionTime { get; set; }
        public Role Role { get; set; }
        //public Uri? Path { get; set; }
    }

    public class Role
    {
        public string Name { get; set; }
        public string Id { get; set; }
    }
}
