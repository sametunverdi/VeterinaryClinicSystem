using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Business;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace VeterinaryClinic.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Manager")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        // GET: api/users/customers
        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers()
        {
            try
            {
                var customers = await _userService.GetAllCustomersAsync();
                return Ok(customers);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "GetCustomers failed");
                return Problem(detail: ex.Message, statusCode: 500);
            }
        }
    }
}
