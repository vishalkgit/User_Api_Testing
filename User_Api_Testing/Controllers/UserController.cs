using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using User_Api_Testing.Model;
using User_Api_Testing.Services;

namespace User_Api_Testing.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }


        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var res = _service.GetAllUser();
            if (res == null)
                return NotFound();
            return Ok(res);
        }


        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var res = _service.GetUserById(id);
            if(res == null)
                return NotFound();
            return Ok(res);
        }

        [HttpPost]
        public IActionResult CreateUser(User user)
        {
            var res = _service.CreateUser(user);
            return CreatedAtAction(nameof(GetUserById), new { id = user.UserId }, user);
        }

    }
}
