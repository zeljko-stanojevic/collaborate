using CollaborateAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CollaborateAPI.DTOs
{
    [Authorize(Roles = "User, Administrator")]
    [ApiController]
    [Route("[controller]")]
    public class ChatController : ControllerBase
    {
        DatabaseAccess dba;
        public ChatController()
        {
            dba = DatabaseAccess.Instance;
        }

        [HttpPost]
        [Route("SendMessage/{chatId}")]
        public async Task<IActionResult> SendMessage([FromBody] Message message, [FromRoute] string chatId)
        {
            dba.SendMessage(chatId, message);
            return Ok();
        }

        [HttpGet]
        [Route("GetMessages/{chatId}")]
        public async Task<IActionResult> GetMessages([FromRoute] string chatId)
        {
            var result = dba.GetMessages(chatId);
            return Ok(result);
        }
    }
}
