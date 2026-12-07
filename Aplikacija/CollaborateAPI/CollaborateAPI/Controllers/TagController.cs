using CollaborateAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Security.Claims;

namespace CollaborateAPI.Controllers
{
    [Authorize(Roles = "User, Administrator")]
    [ApiController]
    [Route("[controller]")]
    public class TagController : ControllerBase
    {

        DatabaseAccess dba;

        public TagController() => dba = DatabaseAccess.Instance;

        [Authorize(Roles = "Administrator")]
        [HttpDelete]
        [Route("DeleteTag/{tagName}")]
        public async Task<IActionResult> DeleteTag([FromRoute] string tagName)
        {
            var result = await dba.DeleteTag(tagName);
            return Ok(result);
        }

        [HttpPost]
        [Route("AddTag")]
        public async Task<IActionResult> AddTag([FromBody] Tag tag)
        {
            var result = await dba.AddTag(tag);
            return Ok(result);
        }

        [Authorize(Roles = "Administrator")]
        [HttpPut]
        [Route("EditTag/{oldTag}")]
        public async Task<IActionResult> EditTag([FromRoute] string oldTag, [FromBody] Tag newTag)
        {
            return Ok(await dba.EditTag(oldTag, newTag));
        }

        
        [HttpGet]
        [Route("GetAllTags")]
        public async Task<IActionResult> GetAllTags()
        {
            var result = await dba.GetAllTags();
            return Ok(result);
        }

        [HttpPost]
        [Route("AddTagsToUser")]
        public async Task<IActionResult> AddTagsToUser([FromBody] string [] tags)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                bool result = await dba.AddTagsToUser(username, tags);
                if (result)
                {
                    return Ok();
                }
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpPost]
        [Route("RemoveTagsFromUser")]
        public async Task<IActionResult> RemoveTagsFromUser([FromBody] string [] tags)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                bool result = await dba.RemoveTagsFromUser(username, tags);
                if (result)
                {
                    return Ok();
                }
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpPost]
        [Route("AddTagsToProject/{projectId}")]
        public async Task<IActionResult> AddTagsToProject([FromRoute] string projectId, [FromBody] string [] tags)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(username, projectId) || role == "Administrator")) return Unauthorized();

                var result = await dba.AddTagsToProject(projectId, tags);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpPost]
        [Route("RemoveTagsFromProject/{projectId}")]
        public async Task<IActionResult> RemoveTagsFromProject([FromRoute] string projectId, [FromBody] string [] tags)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(username, projectId) || role == "Administrator")) return Unauthorized();

                var result = await dba.RemoveTagsFromProject(projectId, tags);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpGet]
        [Route("GetUserTags/{username}")]
        public async Task<IActionResult> GetUserTags([FromRoute] string username)
        {
            var result = await dba.GetUserTags(username);
            if(result != null)
            {
                return Ok(result);
            }
            else return BadRequest();
        }

        [HttpGet]
        [Route("GetProjectTags/{projectId}")]
        public async Task<IActionResult> GetProjectTags([FromRoute] string projectId)
        {
            var result = await dba.GetProjectTags(projectId);
            if (result != null)
                return Ok(result);
            else return BadRequest();
        }

        [HttpPost]
        [Route("UpdateUserTags")]
        public async Task<IActionResult> UpdateUserTags([FromBody] string [] tags)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                bool result = await dba.UpdateUserTags(username, tags);
                if (result)
                {
                    return Ok();
                }
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpPost]
        [Route("UpdateProjectTags/{projectId}")]
        public async Task<IActionResult> UpdateProjectTags([FromRoute] string projectId, [FromBody] string[] tags)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(username, projectId) || role == "Administrator")) return Unauthorized();

                var result = await dba.UpdateTagsProject(projectId, tags);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }
    }
}
