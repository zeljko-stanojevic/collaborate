using CollaborateAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;


namespace CollaborateAPI.Controllers
{
    [Authorize(Roles = "User, Administrator")]
    [ApiController]
    [Route("[controller]")]
    public class ProjectController : ControllerBase
    {

        DatabaseAccess dba;

        public ProjectController()
        {
            dba = DatabaseAccess.Instance;
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("GetPublicProjects")]
        public async Task<IActionResult> GetPublicProjects()
        {
            return Ok(await dba.GetPublicProjects());
        }

        [HttpPost]
        [Route("CreateProject")]
        public async Task<IActionResult> CreateProject([FromBody] Project project)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                string result = await dba.CreateProject(project, username);
                return Ok(new { 
                projectId = result
                });
            }
            else return NotFound();
        }

        [HttpDelete]
        [Route("DeleteProject/{projectId}")]
        public async Task<IActionResult> DeleteProject([FromRoute] string projectId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(username, projectId) || role == "Administrator")) return Unauthorized();

                var result = await dba.DeleteProject(projectId);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpPut]
        [Route("EditProject")]
        public async Task<IActionResult> EditProject([FromBody] Project project)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(username, project.Id) || role == "Administrator")) return Unauthorized();

                var result = await dba.EditProject(project);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpGet]
        [Route("GetProject/{projectID}")]
        public async Task<IActionResult> GetProject([FromRoute] string projectID)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                
                var result = await dba.GetProject(projectID);

                if (result != null)
                    return Ok(result);
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpGet]
        [Route("GetUserProjects/{username}")]
        public async Task<IActionResult> GetUserProjects([FromRoute] string username)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var usernameToken = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                var result = await dba.GetUserProjects(username, username == usernameToken || role == "Administrator");

                if (result != null)
                    return Ok(result);
                else return BadRequest();
            }
            else return NotFound();
        }

        

        [HttpGet]
        [Route("GetProjectMembers/{projectId}")]
        public async Task<IActionResult> GetProjectMembers([FromRoute] string projectID)
        {
            return Ok(await dba.GetProjectMembers(projectID));
        }

        [HttpPost]
        [Route("ChangeProjectLeader/{projectId}/{newLeaderUsername}")]
        public async Task<IActionResult> ChangeProjectLeader([FromRoute] string projectId, [FromRoute] string newLeaderUsername)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(username, projectId) || role == "Administrator")) return Unauthorized();

                var result = await dba.ChangeProjectLeader(newLeaderUsername, projectId);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }
        
        [HttpDelete]
        [Route("LeaveProject/{projectId}")]
        public async Task<IActionResult> LeaveProject([FromRoute] string projectId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(await dba.RoleOnProject(username, projectId))) return Unauthorized();

                var result = await dba.LeaveProject(username, projectId);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }



        [HttpPost]
        [Route("RequestToJoinProject/{projectId}")]
        public async Task<IActionResult> RequestToJoinProject([FromRoute] string projectId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(await dba.RoleOnProject(username, projectId))) return BadRequest();

                var result = await dba.RequestToJoinProject(username, projectId);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpPost]
        [Route("InviteToJoinProject/{username}/{projectId}")]
        public async Task<IActionResult> InviteToJoinProject([FromRoute] string username, [FromRoute] string projectId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var usernameLeader = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(usernameLeader, projectId) || role == "Administrator")) return Unauthorized();

                var result = await dba.InviteToJoinProject(username, projectId);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("RoleOnProject/{projectId}/{username}")]
        public async Task<IActionResult> GetRoleOnProject([FromRoute] string projectId, [FromRoute] string username)
        {
            var result = await dba.RoleOnProject(username, projectId);

            if (result != null)
                return Ok(new
                {
                    role = result
                });
            else return BadRequest();
        }

        [HttpPost]
        [Route("BanUserFromProject/{username}/{projectId}")]
        public async Task<IActionResult> BanUserFromProject([FromRoute] string username, [FromRoute] string projectId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var usernameLeader = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(username, projectId) || role == "Administrator")) return Unauthorized();

                var result = await dba.BanUserFromProject(username, projectId);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpDelete]
        [Route("KickUserFromProject/{username}/{projectId}")]
        public async Task<IActionResult> KickUserFromProject([FromRoute] string username, [FromRoute] string projectId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var usernameLeader = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(username, projectId) || role == "Administrator")) return Unauthorized();

                var result = await dba.LeaveProject(username, projectId);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpDelete]
        [Route("UnbanUserFromProject/{username}/{projectId}")]
        public async Task<IActionResult> UnbanUserFromProject([FromRoute] string username, [FromRoute] string projectId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var usernameLeader = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(username, projectId) || role == "Administrator")) return Unauthorized();

                var result = await dba.UnbanUserFromProject(username, projectId);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpPost]
        [Route("ReplyToInvite/{projectId}")]
        public async Task<IActionResult> ReplyToInvite([FromRoute] string projectId, [FromBody] bool reply)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;

                var result = await dba.ReplyToInvite(username, projectId, reply);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpPost]
        [Route("ReplyToRequest/{username}/{projectId}")]
        public async Task<IActionResult> ReplyToRequest([FromRoute] string username, [FromRoute] string projectId, [FromBody] bool reply)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var usernameLeader = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(usernameLeader, projectId) || role == "Administrator")) return Unauthorized();

                var result = await dba.ReplyToRequest(username, projectId, reply);

                if (result)
                    return Ok();
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpGet]
        [Route("GetRequests/{projectId}")]
        public async Task<IActionResult> GetRequests([FromRoute] string projectId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(username, projectId) || role == "Administrator")) return Unauthorized();

                var result = await dba.GetRequestsForProject(projectId);

                if (result != null)
                    return Ok(result);
                else return BadRequest();
            }
            else return NotFound();
        }

        [HttpGet]
        [Route("GetInvites/{username}")]
        public async Task<IActionResult> GetInvites([FromRoute] string username)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var usernameFromToken = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!(usernameFromToken == username || role == "Administrator")) return Unauthorized();

                    var result = await dba.GetInvitesForProjects(username);

                if (result != null)
                    return Ok(result);
                else return BadRequest();
            }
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
                var result = await dba.SearchProjects(keywords, tags, role == "Administrator");
                
                if (result != null)
                    return Ok(result);
                else return NotFound();
            }
            else return NotFound();
            
        }

        [HttpGet]
        [Route("GetRecommendationsForProject/{projectId}")]
        public async Task<IActionResult> GetRecommendationsForProject([FromRoute] string projectId)
        {
            if (HttpContext.User.Identity is ClaimsIdentity identity)
            {
                var username = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.NameIdentifier)?.Value;
                var role = identity.Claims.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
                if (!("leader" == await dba.RoleOnProject(username, projectId) || role == "Administrator")) return Unauthorized();

                var result = await dba.ReccomendToProject(projectId);

                if (result != null)
                    return Ok(result);
                else return BadRequest();
            }
            else return NotFound();
        }
    }
}
