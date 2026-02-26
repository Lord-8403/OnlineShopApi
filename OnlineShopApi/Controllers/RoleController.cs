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
        private readonly IReadRolesService _readRolesService;
        public RoleController(ICreateRoleService createRoleService,
            ISetPermissionService setPermissionService,
            IReadPermissionService readPermissionService,
            IRemovePermissionService removePermissionService,
            IReadRolesService readRolesService)
        {
            _createRoleService = createRoleService;
            _setPermissionService = setPermissionService;
            _readPermissionService = readPermissionService;
            _removePermissionService = removePermissionService;
            _readRolesService = readRolesService;
        }

        [JwtAuthorize("CreateRole")]
        [HttpPost("CreateRole")]
        public IActionResult CreateRole([FromBody] CreateRoleInputDto model)
        {
            var result = _createRoleService.CreateRole(model);
            return Ok(result);
        }

        [JwtAuthorize("ReadPermissions")]
        [HttpGet("ReadPermissions")]
        public IActionResult ReadPermissions([FromQuery] ReadPermissionInputDto input)
        {
            var result = _readPermissionService.ReadAll(input);
            return Ok(result);
        }

        [JwtAuthorize("SetPermission")]
        [HttpPost("SetPermission")]
        public IActionResult SetPermission([FromBody] SetPermissionInputDto input)
        {
            var result = _setPermissionService.Update(input);
            return Ok(result);
        }

        //[JwtAuthorize("RemovePermission")]
        //[HttpPost("RemovePermission")]
        //public IActionResult Remove([FromBody] RemovePermissionInputDto model)
        //{
        //    var result = _removePermissionService.Remove(model);
        //    return Ok(result);
        //}

        [JwtAuthorize("ReadRole")]
        [HttpGet("readrole")]
        public IActionResult ReadRole()
        {
            var result = _readRolesService.ReadRoles();
            return Ok(result);
        }
    }
}
