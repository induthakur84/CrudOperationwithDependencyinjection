using CrudOperationwithDependencyinjection.Entities;
using CrudOperationwithDependencyinjection.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudOperationwithDependencyinjection.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        // what is the dependency injection?
        // dependency injection rather than writing all the code same controller we
        //call from the outside


        // we are able to achieve abstraction with the interface

        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            //Command and query architecture
            var user = _userService.GetAll();
            return Ok(user);
        }
        [HttpGet("GetById/{id}")]
        public IActionResult GetbyId(int id)
        {
            var user =_userService.GetbyId(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }
        [HttpPost("Add")]
        public IActionResult Add(Usersabc usersabc)
        {
            _userService.Add(usersabc);
            return Ok();
        }
        [HttpPut("Update")]

        public IActionResult Update(Usersabc usersabc)
        {
            _userService.Update(usersabc);
            return Ok();
        }

        [HttpDelete("Delete")]
        public IActionResult Delete(int id)
        {
            _userService.Delete(id);
            return Ok();
        }
    }
}
