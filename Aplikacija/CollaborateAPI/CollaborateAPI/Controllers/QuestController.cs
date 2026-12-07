using CollaborateAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace CollaborateAPI.Controllers
{
    [Authorize(Roles = "User, Administrator")]
    [Route("[controller]")]
    [ApiController]
    public class QuestController : ControllerBase
    {
        DatabaseAccess dba;

        public QuestController()
        {
            dba = DatabaseAccess.Instance;
        }

        [HttpPost]
        [Route("CreateQuest/{projectId}/{parentId}")]
        public async Task<IActionResult> CreateQuest([FromBody] Quest quest, [FromRoute] string projectId, [FromRoute] string parentId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                var roleOnProject = await dba.RoleOnProject(username, projectId);
                if (!(!string.IsNullOrEmpty(roleOnProject) || role == "Administrator")) return Unauthorized();
                quest.Id = Guid.NewGuid().ToString();
                quest.DateCreated = DateTime.Now;
                var result = await dba.AddQuest(quest, parentId);

                if (result != null)
                    return Created($"Quest/GetQuest/{quest.Id}", quest);
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpGet]
        [Route("GetQuest/{questId}")]
        public async Task<IActionResult> GetQuest([FromRoute] string questId)
        {
            var result = await dba.GetQuest(questId);
            if (result != null)
                return Ok(result);
            return NotFound();
        }

        [HttpPut]
        [Route("EditQuest/{projectId}")]
        public async Task<IActionResult> EditQuest([FromRoute] string projectId, [FromBody] Quest quest)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(username, projectId) || role == "Administrator")) return Unauthorized();
                
                var result = await dba.EditQuest(quest);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpDelete]
        [Route("DeleteQuest/{projectId}/{taskId}")]
        public async Task<IActionResult> DeleteQuest([FromRoute] string projectId, [FromRoute] string questId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(username, projectId) || role == "Administrator")) return Unauthorized();

                var result = await dba.DeleteQuest(questId);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpGet]
        [Route("GetSubquests/{projectId}/{parentId}")]
        public async Task<IActionResult> GetSubquests([FromRoute] string projectId, [FromRoute] string parentId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!(!string.IsNullOrEmpty(await dba.RoleOnProject(username, projectId)) || role == "Administrator")) return Unauthorized();

                var result = await dba.GetSubQuests(parentId);

                if (result != null)
                    return Ok(result);
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpPost]
        [Route("AddComment/{projectId}/{taskId}")]
        public async Task<IActionResult> LeaveComment([FromRoute] string taskId, [FromRoute] string projectId, [FromBody] Comment comment)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!(!string.IsNullOrEmpty(await dba.RoleOnProject(username, projectId)) || role == "Administrator")) return Unauthorized();

                var result = await dba.AddComment(taskId, username, comment);

                if (result != null)
                    return Ok(result);
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpPut]
        [Route("EditComment/{projectId}/{taskId}")]
        public async Task<IActionResult> EditComment([FromRoute] string taskId, [FromRoute] string projectId, [FromBody] Comment comment)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!(!string.IsNullOrEmpty(await dba.RoleOnProject(username, projectId)) || role == "Administrator")) return Unauthorized();

                var result = await dba.EditComment(taskId, comment);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpDelete]
        [Route("DeleteComment/{projectId}/{taskId}/{commentId}")]
        public async Task<IActionResult> DeleteComment([FromRoute] string taskId, [FromRoute] string projectId, [FromRoute] int commentId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!(!string.IsNullOrEmpty(await dba.RoleOnProject(username, projectId)) || role == "Administrator")) return Unauthorized();

                var result = await dba.DeleteComment(taskId, commentId);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpGet]
        [Route("GetComments/{projectId}/{taskId}")]
        public async Task<IActionResult> GetComments([FromRoute] string taskId, [FromRoute] string projectId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!(!string.IsNullOrEmpty(await dba.RoleOnProject(username, projectId)) || role == "Administrator")) return Unauthorized();

                var result = await dba.GetComments(taskId);

                if (result != null)
                    return Ok(result);
                else return BadRequest();
            }

            else return NotFound();
        }

        [HttpPost]
        [Route("ChageQuestStatus/{projectId}/{questId}")]
        public async Task<IActionResult> ChageQuestStatus([FromRoute] string questId, [FromRoute] string projectId, [FromBody] bool status)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!(!string.IsNullOrEmpty(await dba.RoleOnProject(username, projectId)) || role == "Administrator")) return Unauthorized();

                var result = await dba.ChangeQuestStatus(questId, status);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }
    }
}
