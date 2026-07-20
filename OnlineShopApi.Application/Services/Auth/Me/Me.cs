using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.Auth.Me
{
    public class Me : IMe
    {
        private readonly IMainContext _mainContext;
        private readonly IGregorianDateToPersian _gregorianDateToPersian;

        public Me(IMainContext mainContext,
            IGregorianDateToPersian gregorianDateToPersian)
        {
            _mainContext = mainContext;
            _gregorianDateToPersian = gregorianDateToPersian;
        }

        public GenericResultDto<UserDto> AuthMe(string id)
        {
            var result = new GenericResultDto<UserDto>();

            var existUser = _mainContext.Users.SingleOrDefault(p => p.Id == id);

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

            var userDto = new UserDto
            {
                Id = existUser.Id,
                Name = existUser.Name,
                Email = existUser.Email,
                Phone = existUser.Phone,
                Role = role,
                CreationTime = _gregorianDateToPersian.ToPersianDateTime(existUser.CreationTime)
            };

            return result.OperationSuccessful(userDto);
        }
    }

    public class UserDto
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? CreationTime { get; set; }
        public Role Role { get; set; }
    }

    public class Role
    {
        public string Name { get; set; }
        public string Id { get; set; }
    }
}
