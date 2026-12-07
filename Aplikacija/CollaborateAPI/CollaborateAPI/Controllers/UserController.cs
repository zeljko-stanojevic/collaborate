using CollaborateAPI.DTOs;
using CollaborateAPI.Models;
using CollaborateAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;


namespace CollaborateAPI.Controllers
{
    [Authorize(Roles = "User, Administrator")]
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {

        DatabaseAccess dba;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        
        public UserController(IConfiguration config, ITokenService tokenService)
        {
            dba = DatabaseAccess.Instance;
            _config = config;
            _tokenService = tokenService;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] UserDTO user)
        {
            if (await dba.DoesUsernameAlreadyExist(user.Username))
                return BadRequest("Username is taken.");
            if (await dba.DoesEmailAlreadyExist(user.Email))
                return BadRequest("There is already an account with this email.");
            if (user.Username.Length < 4) return BadRequest("Username too short.");
            if (!user.Email.Contains("@")) return BadRequest("Email is not valid.");
            if (user.Password.Length < 8) return BadRequest("Password is too short.");

            var result = await dba.Register(user);
            
            return Ok(new { 
                username = user.Username });
        }
       
        [AllowAnonymous]
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginInfo)
        {
            User user = await dba.Login(loginInfo);
            if (user != null)
            {
                var generatedToken = _tokenService.BuildToken(_config["Jwt:Key"].ToString(), _config["Jwt:Issuer"].ToString(), user);
                if (generatedToken != null)
                {
                    return Ok(new { 
                        accessToken = generatedToken,
                        user
                    });
                }
                else return BadRequest("Error generating token.");
            }
            else return BadRequest("Couldn't find account with that combination of email and password. Please check your login information and try again!");
        }

        [HttpGet]
        [Route("GetUser/{username}")]
        public async Task<IActionResult> GetUser([FromRoute] string username)
        {
            var result = await dba.GetWithUsername(username);
            if (result != null)
                return Ok(result);
            else return BadRequest();
        }

        [HttpDelete]
        [Route("DeleteAccount")]
        public async Task<IActionResult> DeleteAccount()
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;

                var result = await dba.DeleteAccount(username);
                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();

        }

        [HttpPut]
        [Route("EditUser")]
        public async Task<IActionResult> EditUser([FromBody] User newUserInfo)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var result = await dba.EditUser(username, newUserInfo);
                
                if (result != null)
                    return Ok(result);
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpPut]
        [Route("ChangePassword/{username}")]
        public async Task<IActionResult> ChangePassword([FromBody] PasswordChangeDTO dto, [FromRoute] string username)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var usernameToken = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (username == usernameToken || role == "Administrator")
                {
                    if (await dba.Login(new LoginDTO { Email = "", Username = username, Password = dto.OldPassword }) != null)
                    {
                        if (await dba.UpdatePassword(username, dto.NewPassword))
                        {
                            return Ok();
                        }
                        else return BadRequest("Something went wrong with changing your password.");
                    }
                    else return BadRequest("Incorrect password.");
                }
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpPost]
        [Route("Follow/{followed}")]
        public async Task<IActionResult> Follow([FromRoute] string followed)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var result = await dba.Follow(username, followed);
                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpDelete]
        [Route("Unfollow/{followed}")]
        public async Task<IActionResult> Unfollow([FromRoute] string followed)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var result = await dba.Unfollow(username, followed);
                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpGet]
        [Route("GetUserFollowers")]
        public async Task<IActionResult> GetUserFollowers()
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var result = await dba.GetUserFollowers(username);
                foreach (UserDTO item in result)
                {
                    item.Password = null;
                }
                if (result != null)
                    return Ok(result);
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpGet]
        [Route("GetUserFollowing")]
        public async Task<IActionResult> GetUserFollowing()
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var result = await dba.GetUserFollowing(username);
                foreach(UserDTO item in result)
                {
                    item.Password = null;
                }
                if (result != null)
                    return Ok(result);
                else return NotFound();
            }
            else return NotFound();
        }

        [Authorize(Roles = "Administrator")]
        [HttpDelete]
        [Route("DeleteUserAdmin/{username}")]
        public async Task<IActionResult> DeleteUserAdmin([FromRoute] string username)
        {
            var result = await dba.DeleteAccount(username);
            if (result)
                return Ok();
            else return BadRequest();
        }

        [Authorize(Roles = "Administrator")]
        [HttpPut]
        [Route("EditUserAdmin/{username}")]
        public async Task<IActionResult> EditUserAdmin([FromRoute] string username, [FromBody] User user)
        {
            var result = await dba.EditUser(username, user);
            if (result != null)
                return Ok(result);
            else return BadRequest();
        }

        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [Route("PromoteToAdministrator/{username}")]
        public async Task<IActionResult> PromoteToAdmin([FromRoute] string username)
        {
            var result = await dba.PromoteToAdmin(username);
            if (result)
                return Ok();
            else return BadRequest();
        }

        [HttpPost]
        [Route("ReportIssue")]
        public async Task<IActionResult> ReportIssue([FromBody] IssueDTO issue)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                return Ok(await dba.ReportIssue(username, issue));
            }
            else return NotFound();
            
        }
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        [Route("GetIssues")]
        public async Task<IActionResult> GetIssues()
        {
            var result = await dba.GetIssues();
            if (result != null)
                return Ok(result);
            else return NotFound();
        }

        [HttpPost]
        [Route("Search/{keywords}")]
        public async Task<IActionResult> Search([FromRoute] string keywords, [FromBody] string [] tags)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                var result = await dba.SearchUsers(keywords, tags, role == "Administrator");
                if (result != null)
                    return Ok(result);
                else return NotFound();
            }
            else return NotFound();
            
        }
    }
}
