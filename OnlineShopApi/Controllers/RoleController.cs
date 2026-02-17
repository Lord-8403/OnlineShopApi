using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.PermissionServices.Commands.RemovePermission;
using OnlineShopApi.Application.Services.PermissionServices.Commands.SetPermission;
using OnlineShopApi.Application.Services.PermissionServices.Queries.ReadAll;
using OnlineShopApi.Application.Services.RoleServices.Commonds.Create;
using OnlineShopApi.Common.Security;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : Controller
    {
        private readonly ICreateRoleService _createRoleService;
        private readonly ISetPermissionService _setPermissionService;
        private readonly IReadPermissionService _readPermissionService;
        private readonly IRemovePermissionService _removePermissionService;
        public RoleController(ICreateRoleService createRoleService,
            ISetPermissionService setPermissionService,
            IReadPermissionService readPermissionService,
            IRemovePermissionService removePermissionService)
        {
            _createRoleService = createRoleService;
            _setPermissionService = setPermissionService;
            _readPermissionService = readPermissionService;
            _removePermissionService = removePermissionService;
        }

        //[JwtAuthorize("CreateRole")]
        [HttpPost("CreateRole")]
        public IActionResult CreateRole([FromForm] CreateRoleInputDto model)
        {
            var result = _createRoleService.CreateRole(model);
            return Ok(result);
        }

        //[JwtAuthorize("ReadPermissions")]
        [HttpGet("ReadPermissions")]
        public IActionResult ReadPermissions([FromForm] ReadPermissionInputDto input)
        {
            var result = _readPermissionService.ReadAll(input);
            return Ok(result);
        }

        //[JwtAuthorize("SetPermission")]
        [HttpPost("SetPermission")]
        public IActionResult SetPermission([FromForm] SetPermissionInputDto input)
        {
            var result = _setPermissionService.Set(input);
            return Ok(result);
        }

        //[JwtAuthorize("RemovePermission")]
        [HttpPost("RemovePermission")]
        public IActionResult Remove([FromForm] RemovePermissionInputDto model)
        {
            var result = _removePermissionService.Remove(model);
            return Ok(result);
        }
    }
}
