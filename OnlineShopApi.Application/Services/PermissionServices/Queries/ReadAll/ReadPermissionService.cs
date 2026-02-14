using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.PermissionServices.Queries.ReadAll
{
    public class ReadPermissionService : IReadPermissionService
    {
        private readonly IMainContext _mainContext;
        public ReadPermissionService(IMainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public ReadPermissionOutputDto ReadAll(ReadPermissionInputDto model)
        {
            var permissions = _mainContext.Permissions.Where(p => !p.IsDeleted).AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.Search))
            {
                permissions = permissions.Where(i => i.Name!.Contains(model.Search) || i.Id.Contains(model.Search));
            }

            var result = permissions.Select(p => new ReadPermissionDto
            {
                Id = p.Id,
                Name = p.Name,
            }).ToList();

            return new ReadPermissionOutputDto
            {
                Permissions = result
            };
        }
    }
}
