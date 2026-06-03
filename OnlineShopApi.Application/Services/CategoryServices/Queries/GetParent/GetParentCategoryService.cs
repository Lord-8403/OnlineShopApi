using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.Upload;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CategoryServices.Queries.GetParent
{
    public class GetParentCategoryService : IGetParentCategoryService
    {
        private readonly IMainContext _mainContext;
        private readonly FileConfiguration _file;
        public GetParentCategoryService(IMainContext mainContext, IOptions<FileConfiguration> file)
        {
            _mainContext = mainContext;
            _file = file.Value;
        }

        public GenericResultDto<List<GetParentCategoryDto>> GetParent()
        {
            var result = new GenericResultDto<List<GetParentCategoryDto>>();

            var parents = _mainContext.Categories.Include(a => a.Asset).Where(p =>
            p.ParentId == null ||
            p.ParentId == "" ||
            string.IsNullOrEmpty(p.ParentId)).AsQueryable();

            var delete = parents.Where(p => !p.IsDeleted).AsQueryable();

            var query = delete.Select(l => new GetParentCategoryDto
            {
                Id = l.Id,
                Name = l.Name,
                AssetId = l.AssetId,
                ParentDescription = l.Description,
                Path = l.Asset != null ? _file.ToUri(l.Asset.Path) : null
            }).ToList();

            return result.OperationSuccessful(query);
        }
    }

    public class GetParentCategoryDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ParentDescription { get; set; }
        public string AssetId { get; set; }
        public Uri? Path { get; set; }
    }
}
