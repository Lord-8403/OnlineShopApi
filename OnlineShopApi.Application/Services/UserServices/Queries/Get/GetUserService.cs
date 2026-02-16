using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.DateTimes;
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
        public GetUserService(IMainContext mainContext, IGregorianDateToPersian gregorianDateToPersian)
        {
            _mainContext = mainContext;
            _gregorianDateToPersian = gregorianDateToPersian;
        }

        public GenericResultDto<GetUserDto> GetUser(GetUserInputDto input)
        {
            var result = new GenericResultDto<GetUserDto>();

            var existUser = _mainContext.Users.SingleOrDefault(p => p.Id == input.UserId && !p.IsDeleted);

            if (existUser == null)
            {
                return result.OperationFailed("کالا موجود نیست");
            }

            var userDto = new GetUserDto 
            { 
                Id = existUser.Id,
                Name = existUser.Name,
                Email = existUser.Email,
                Phone = existUser.Phone,
                Role = existUser.Role,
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
        public string? Role { get; set; }
        public string? CreationTime { get; set; }
        public string? DeletionTime { get; set; }
    }
}
