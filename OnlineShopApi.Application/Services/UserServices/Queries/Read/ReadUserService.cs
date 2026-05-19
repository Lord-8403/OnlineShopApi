using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.ProductServices.Queries.RaedAll;
using OnlineShopApi.Common.DateTimes;
using OnlineShopApi.Common.Pagination;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.UserServices.Queries.Read
{
    public class ReadUserService : IReadUserService
    {
        private readonly IMainContext _mainContext;
        private readonly IGregorianDateToPersian _gregorianDateToPersian;
        public ReadUserService(IMainContext mainContext, IGregorianDateToPersian gregorianDateToPersian)
        {
            _mainContext = mainContext;
            _gregorianDateToPersian = gregorianDateToPersian;
        }

        public ReadUserOutputDto ReadUser(ReadUserInputDto model)
        {
            var users = _mainContext.Users.Where(s => !s.IsDeleted).AsQueryable();

            if (!string.IsNullOrEmpty(model.SearchName))
            {
                users = users.Where(s => s.Name.Contains(model.SearchName) || s.Email.Contains(model.SearchName));
            }

            if (!string.IsNullOrEmpty(model.SearchRole))
            {
                var role = _mainContext.Roles.SingleOrDefault(r => r.Id == model.SearchRole);
                if (role is not null)
                {
                    users = users.Where(s => s.Role == role.RoleName);
                }
            }

            if (model.IsDeleted)
            {
                users = users.Where(u => u.IsDeleted);
            }
            else
            {
                users = users.Where(u => !u.IsDeleted);
            }

            var FromDateTime = model.FromDateTime.ToGregorianDateTime();

            if (FromDateTime.IsSuccess)
            {
                users = users.Where(v => v.CreationTime > FromDateTime.Model);
            }

            var ToDateTime = model.ToDateTime.ToGregorianDateTime();

            if (ToDateTime.IsSuccess)
            {
                users = users.Where(v => v.CreationTime < ToDateTime.Model);
            }

            users = users.OrderByDescending(p => p.CreationTime);

            users = users.ToPaged(model.PageNumber, model.PageSize, out int RowsCount, out int PageStartRow);

            var result = users.Select(u => new ReadUserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Phone = u.Phone,
                RoleName = u.Role,
                //RoleId = u.UserInRole.RoleId,
                CreationTime = _gregorianDateToPersian.ToPersianDateTime(u.CreationTime),
            }).ToList();

            return new ReadUserOutputDto
            {
                Users = result,
                RowsCount = RowsCount,
                PageStartRow = PageStartRow,
                Filter = model
            };
        }
    }
}
