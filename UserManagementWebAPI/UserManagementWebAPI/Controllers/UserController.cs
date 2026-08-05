using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UserManagementWebAPI.Data;
using UserManagementWebAPI.DTO_s;
using UserManagementWebAPI.Entities;
using UserManagementWebAPI.Services.Interfaces;

namespace UserManagementWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            this._service = service;   
        }

        [HttpPost]
        [Route("CreateUser")]
        public IActionResult CreateUser(CreateUserDTO request)
        {
           
           _service.CreateUser(request);
            return Ok(request);
        }
    }
}
