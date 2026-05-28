using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.CategoryServices.Commands.Create;
using OnlineShopApi.Application.Services.CategoryServices.Commands.Delete;
using OnlineShopApi.Application.Services.CategoryServices.Commands.Edit;
using OnlineShopApi.Application.Services.CategoryServices.Commands.MoveTo;
using OnlineShopApi.Application.Services.CategoryServices.Commands.SetSubset;
using OnlineShopApi.Application.Services.CategoryServices.Queries.GetChildren;
using OnlineShopApi.Application.Services.ProductServices.Commonds.DefineDiscount;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _createCategoryService;
        private readonly IReadCategoryService _readCategoryService;
        private readonly IEditCategoryService _editCategoryService;
        private readonly IReadTreeCategoryService _readTreeCategoryService;
        private readonly ISetSubsetCategoryService _setSubsetCategoryService;
        private readonly IMoveToCategoryService _moveToCategoryService;
        private readonly IGetParentCategoryService _GetParentCategoryService;
        private readonly IGetChildrenCategoryService _getChildrenCategoryService;
        private readonly IDeleteCategoryService _deleteCategoryService;
        public CategoryController(IReadCategoryService readCategoryService,
            IEditCategoryService editCategoryService,
            IReadTreeCategoryService readTreeCategoryService,
            ISetSubsetCategoryService setSubsetCategoryService,
            ICategoryService createCategoryService,
            IMoveToCategoryService moveToCategoryService,
            IGetParentCategoryService getParentCategoryService,
            IGetChildrenCategoryService getChildrenCategoryService,
            IDeleteCategoryService deleteCategoryService)
        {
            _readCategoryService = readCategoryService;
            _editCategoryService = editCategoryService;
            _readTreeCategoryService = readTreeCategoryService;
            _setSubsetCategoryService = setSubsetCategoryService;
            _createCategoryService = createCategoryService;
            _moveToCategoryService = moveToCategoryService;
            _GetParentCategoryService = getParentCategoryService;
            _getChildrenCategoryService = getChildrenCategoryService;
            _deleteCategoryService = deleteCategoryService;
        }

        [JwtAuthorize("CreateCategory")]
        [HttpPost("CreateCategory")]
        public IActionResult CreateCategory([FromBody] CreateCategoryInputDto input)
        {
            var result = _createCategoryService.CreateCategory(input);
            return Ok(result);
        }

        [JwtAuthorize("ReadCategories")]
        [HttpGet("ReadCategories")]
        public IActionResult ReadCategories()
        {
            var result = _readCategoryService.RaedCategories();
            return Ok(result);
        }

        [JwtAuthorize("UpdateCategory")]
        [HttpPut("UpdateCategory")]
        public IActionResult UpdateCategory([FromBody] EditCategoryInputDto model)
        {
            var result = _editCategoryService.EditCategory(model);
            return Ok(result);
        }

        [JwtAuthorize("SetSubsetCategory")]
        [HttpPost("SetSubsetCategory")]
        public IActionResult SetSub([FromBody] SetSubsetCategoryInputDto model)
        {
            var result = _setSubsetCategoryService.SetSub(model);
            return Ok(result);
        }

        [HttpGet("GetTree")]
        public IActionResult GetTreeCategories()
        {
            var result = _readTreeCategoryService.GetCategoryTree();
            return Ok(result);
        }

        [JwtAuthorize("Displacement")]
        [HttpPost("Displacement")]
        public IActionResult Displacement([FromBody] MoveToCategoryInputDto model)
        {
            var result = _moveToCategoryService.Move(model);
            return Ok(result);
        }

        [JwtAuthorize("GetParents")]
        [HttpGet("GetParents")]
        public IActionResult GetParents()
        {
            var result = _GetParentCategoryService.GetParent();
            return Ok(result);
        }
            
        [JwtAuthorize("GetChildren")]
        [HttpGet("GetChildren")]
        public IActionResult GetChildrens([FromQuery] GetChildrenCategoryInputDto model)
        {
            var result = _getChildrenCategoryService.GetChildren(model);
            return Ok(result);
        }

        [JwtAuthorize("DeleteCategory")]
        [HttpDelete]
        public IActionResult Delete(DeleteCategoryInputDto model)
        {
            var result = _deleteCategoryService.Delete(model);
            return Ok(result);
        }
    }
}
