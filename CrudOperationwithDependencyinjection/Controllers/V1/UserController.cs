using CrudOperationwithDependencyinjection.Entities;
using CrudOperationwithDependencyinjection.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;

namespace CrudOperationwithDependencyinjection.Controllers.V1
{
    // ==========================================================================================
    // 🎓 STUDENT EDUCATION NOTE: WHAT IS API VERSIONING & WHY IS IT IMPORTANT?
    // ==========================================================================================
    // 📚 WHAT IS API VERSIONING?
    // API versioning is the system of managing updates to your Web API so that new changes 
    // can be rolled out progressively without breaking applications that already depend on it.
    //
    // ❓ WHY IS API VERSIONING CRITICAL IN PRODUCTION?
    // Imagine you built a mobile app used by 1,000,000 users. If you change a database column 
    // or modify the output of your API (like renaming "Username" to "UserLoginName"), all installed 
    // mobile apps that haven't updated yet will immediately crash!
    // By versioning your API (e.g., maintaining /api/v1/User and adding /api/v2/User):
    //   1. Legacy clients can continue to run smoothly using /api/v1/User.
    //   2. New clients can be developed to query the updated contract on /api/v2/User.
    //   3. Developers can phase out /api/v1/User gradually with "deprecation warnings" over time.
    //
    // 🛠️ HOW IT WORKS IN ASP.NET CORE:
    // - [ApiVersion("1.0")]: Tells ASP.NET Core that this controller contains Version 1.0 endpoints.
    // - Route("api/v{version:apiVersion}/[controller]"): The route template.
    //   The token '{version:apiVersion}' dynamically evaluates to the version requested.
    //   For this controller, the resolved URL route is: http://localhost:PORT/api/v1/User
    // ==========================================================================================

    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        // Dependency Injection (DI) through constructor:
        // Injecting the User service interface abstraction rather than hard-coding service instantiation.
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// GET api/v1/User/GetAll
        /// Retrieves users with pagination, searching, and sorting in V1.0 format.
        /// </summary>
        [HttpGet("GetAll")]
        public IActionResult GetAll(
            [FromQuery] string? search,
            [FromQuery] string? sortBy,
            [FromQuery] bool isDescending = false,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            // In API Version 1, we return the plain array to avoid breaking legacy clients expecting a list,
            // but we still support server-side pagination, searching, and sorting.
            var users = _userService.GetAll(search, sortBy, isDescending, pageNumber, pageSize, out int _);
            return Ok(users);
        }

        /// <summary>
        /// GET api/v1/User/GetById/{id}
        /// Retrieves a user by ID in V1.0 format.
        /// </summary>
        [HttpGet("GetById/{id}")]
        public IActionResult GetbyId(int id)
        {
            var user = _userService.GetbyId(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        /// <summary>
        /// POST api/v1/User/Add
        /// Adds a new user in V1.0 format.
        /// </summary>
        [HttpPost("Add")]
        public IActionResult Add(Usersabc usersabc)
        {
            _userService.Add(usersabc);
            return Ok();
        }

        /// <summary>
        /// PUT api/v1/User/Update
        /// Updates a user in V1.0 format.
        /// </summary>
        [HttpPut("Update")]
        public IActionResult Update(Usersabc usersabc)
        {
            _userService.Update(usersabc);
            return Ok();
        }

        /// <summary>
        /// DELETE api/v1/User/Delete?id=X
        /// Deletes a user by ID.
        /// </summary>
        [HttpDelete("Delete")]
        public IActionResult Delete(int id)
        {
            _userService.Delete(id);
            return Ok();
        }
    }
}
