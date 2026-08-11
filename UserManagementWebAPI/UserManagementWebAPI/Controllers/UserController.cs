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
        public async Task<IActionResult> CreateUser(CreateUserDTO request)
        {

            await _service.CreateUser(request);
            return Ok();
        }

        [HttpPut("UpdateUser/{UserId:guid}")]
        public async Task<IActionResult> UpdateUser(Guid UserId,[FromBody] UpdateUserDTO request)
        {
         var updateuser = await _service.UpdateUser(UserId, request); 
            if(updateuser == null)
            {
                return NotFound();
            }

            else
            {
                return Ok(updateuser);
            }
        }


        [HttpDelete("DeleteUser/{UserId:guid}")]
        public async Task<IActionResult> DeleteUser(Guid UserId)
        {

         var user =  await _service.DeleteUser(UserId);
            if (!user)
            
                return NotFound();
            

            return Ok("User Has been Deleted Successfully");
        }

        [HttpGet("GetAllUser")]
        public async Task <IActionResult> GetAllUser()
        {
          var user = await _service.GetAllUser();
            return Ok(user);
        }


    }
}
