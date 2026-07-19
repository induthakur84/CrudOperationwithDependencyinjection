using CrudOperationwithDependencyinjection.Entities;
using CrudOperationwithDependencyinjection.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;

namespace CrudOperationwithDependencyinjection.Controllers.V2
{
    // ==========================================================================================
    // 🎓 STUDENT EDUCATION NOTE: COMPARING API VERSION 1 (V1) AND VERSION 2 (V2)
    // ==========================================================================================
    // ⚠️ THE PROBLEM (Breaking Change):
    // In V1, the GET /api/v1/User/GetAll endpoint returns a plain JSON array:
    // [ { "id": 1, "name": "...", "email": "..." } ]
    //
    // Suppose we decide that the API should also return metadata like "totalCount" and "requestedAt".
    // If we changed V1 to return:
    // { "totalCount": 1, "data": [ { "id": 1, "name": "...", "email": "..." } ] }
    // All current mobile apps/clients would crash because they are expecting an Array, not an Object!
    //
    // 🎉 THE SOLUTION: API VERSIONING (V2)
    // We keep V1 as is, and introduce V2 here.
    // In V2, we implement the wrapped response object.
    // - Legacy clients call /api/v1/User/GetAll -> Gets plain array (No Crash).
    // - Modern clients call /api/v2/User/GetAll -> Gets wrapped object with metadata.
    // ==========================================================================================

    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// GET api/v2/User/GetAll
        /// Retrieves users with pagination, searching, and sorting, wrapped in an envelope object with pagination metadata.
        /// This demonstrates how a breaking change can be rolled out safely as V2.
        /// </summary>
        [HttpGet("GetAll")]
        public IActionResult GetAll(
            [FromQuery] string? search,
            [FromQuery] string? sortBy,
            [FromQuery] bool isDescending = false,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            // Call service method with pagination parameters. EF Core processes filtering, sorting,
            // and pagination on the database side and returns the count before paging.
            var users = _userService.GetAll(search, sortBy, isDescending, pageNumber, pageSize, out int totalCount);
            
            // Calculate helper properties for client navigation
            int totalPages = (int)System.Math.Ceiling((double)totalCount / pageSize);

            // Wrap the data in an envelope object with comprehensive page navigation properties
            var response = new
            {
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages,
                HasPreviousPage = pageNumber > 1,
                HasNextPage = pageNumber < totalPages,
                RequestedAt = System.DateTime.UtcNow,
                Data = users
            };

            return Ok(response);
        }

        /// <summary>
        /// GET api/v2/User/GetById/{id}
        /// Retrieves a user by ID in V2.0 format.
        /// Demonstrates a breaking/contract change where we return an object wrapper with an extra property.
        /// </summary>
        [HttpGet("GetById/{id}")]
        public IActionResult GetbyId(int id)
        {
            var user = _userService.GetbyId(id);
            if (user == null)
            {
                return NotFound();
            }

            // Return user info in an updated object format
            var response = new
            {
                User = user,
                IsActiveInSystem = true // Let's pretend V2 includes additional calculated properties
            };

            return Ok(response);
        }

        /// <summary>
        /// POST api/v2/User/Add
        /// Adds a user.
        /// </summary>
        [HttpPost("Add")]
        public IActionResult Add(Usersabc usersabc)
        {
            _userService.Add(usersabc);
            return Ok();
        }

        /// <summary>
        /// PUT api/v2/User/Update
        /// Updates a user.
        /// </summary>
        [HttpPut("Update")]
        public IActionResult Update(Usersabc usersabc)
        {
            _userService.Update(usersabc);
            return Ok();
        }

        /// <summary>
        /// DELETE api/v2/User/Delete?id=X
        /// Deletes a user.
        /// </summary>
        [HttpDelete("Delete")]
        public IActionResult Delete(int id)
        {
            _userService.Delete(id);
            return Ok();
        }
    }
}
