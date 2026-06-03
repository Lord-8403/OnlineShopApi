using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineShop.Common.GenericDtos;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Common.Upload;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopApi.Application.Services.CategoryServices.Queries.GetChildren
{
    public class GetChildrenCategoryService : IGetChildrenCategoryService
    {
        private readonly IMainContext _mainContext;
        private readonly FileConfiguration _file;
        public GetChildrenCategoryService(IMainContext mainContext, IOptions<FileConfiguration> file)
        {
            _mainContext = mainContext;
            _file = file.Value;
        }

        public GenericResultDto<List<GetChildrenCategoryDto>> GetChildren(GetChildrenCategoryInputDto model)
        {
            var result = new GenericResultDto<List<GetChildrenCategoryDto>>();

            var currentParent = _mainContext.Categories.Include(a => a.Asset).SingleOrDefault(p => p.Id == model.ParentId && !p.IsDeleted);

            if (currentParent is null)
            {
                return result.OperationFailed("دسته بندی با این شناسه وجود ندارد");
            }

            var childs = _mainContext.Categories.Where(c => c.ParentId == model.ParentId && !c.IsDeleted).AsQueryable();

            var query = childs.Select(s => new GetChildrenCategoryDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                AssetId = s.AssetId,
                Path = s.Asset != null ? _file.ToUri(s.Asset.Path) : null
            }).ToList();

            return result.OperationSuccessful(query);
        }
    }

    public class GetChildrenCategoryDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string AssetId { get; set; }
        public Uri? Path { get; set; }
    }

    public class GetChildrenCategoryInputDto
    {
        [Required(ErrorMessage = "شناسه دسته‌بندی الزامی است")]
        [MaxLength(100, ErrorMessage = "شناسه دسته‌بندی حداکثر 50 کاراکتر می‌تواند باشد")]
        public string ParentId { get; set; }
    }
}
