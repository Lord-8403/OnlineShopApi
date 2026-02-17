using Microsoft.AspNetCore.Mvc;
using OnlineShopApi.Application.Interfaces;
using OnlineShopApi.Application.Services.UserServices.Commonds.Create;
using OnlineShopApi.Application.Services.UserServices.Commonds.Update;
using OnlineShopApi.Application.Services.UserServices.Queries.Get;
using OnlineShopApi.Application.Services.UserServices.Queries.Read;
using OnlineShopApi.Common.Security;

namespace OnlineShopApi.Presentation.AdminPanel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ICreateUserService _createUserService;
        private readonly IUpdateUserService _updateUserService;
        private readonly IDeleteUserService _deleteUserService;
        private readonly IReadUserService _readUserService;
        private readonly IGetUserService _getUserService;
        public UserController(ICreateUserService createUserService,
            IUpdateUserService updateUserService,
            IDeleteUserService deleteUserService,
            IReadUserService readUserService,
            IGetUserService getUserService)
        {
            _createUserService = createUserService;
            _updateUserService = updateUserService;
            _deleteUserService = deleteUserService;
            _readUserService = readUserService;
            _getUserService = getUserService;
        }
        //[AllowAnonymous] -> ویژگی -> [Authorize] -> را لغو می کند 

        //[JwtAuthorize("CreateUser")]
        [HttpPost("Create")]
        public IActionResult Create([FromBody] CreateUserInputDto model)
        {
            var result = _createUserService.CreateUser(model);
            return Ok(result);
        }

        //[JwtAuthorize("DeleteUser")]
        [HttpDelete]
        public IActionResult Delete([FromQuery] string id)
        {
            var result = _deleteUserService.DeleteUser(id);
            return Ok(result);
        }

        //[JwtAuthorize("UpdateUser")]
        [HttpPut("Update")]
        public IActionResult Update([FromBody] UpdateUserInputDto model)
        {
            var result = _updateUserService.UpdateUser(model);
            return Ok(result);
        }

        //[JwtAuthorize("ReadUser")]
        [HttpGet("ReadAll")]
        public IActionResult ReadUser([FromQuery] ReadUserInputDto input)
        {
            var result = _readUserService.ReadUser(input);
            return Ok(result);
        }

        //[JwtAuthorize("GetUser")]
        [HttpGet]
        public IActionResult GetUser([FromQuery] GetUserInputDto id)
        {
            var result = _getUserService.GetUser(id);
            return Ok(result);
        }
    }
}
