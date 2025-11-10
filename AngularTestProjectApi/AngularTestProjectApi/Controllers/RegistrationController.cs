using AngularTestProjectApi.Application.Interfaces;
using AngularTestProjectApi.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace AngularTestProjectApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistration registration;

        public RegistrationController(IRegistration _registration)
        {
            registration = _registration;
        }

        [HttpGet("GetBranches")]
        public async Task<IActionResult> GetBranches()
        {
            try
            {
                var result = await registration.GetBranchesAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("CheckIfUsernameUnique")]
        public async Task<IActionResult> CheckIfUsernameUnique(string username)
        {
            try
            {
                var result = await registration.CheckIfUsernameUniqueAsync(username);

                return Ok(result);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("RegisterNewUser")]
        public async Task<IActionResult> RegisterNewUser(RegistrationDTO registrationDTO)
        {
            try
            {
                await registration.RegisterNewUser(registrationDTO);

                return Ok("User has been successfully added");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
