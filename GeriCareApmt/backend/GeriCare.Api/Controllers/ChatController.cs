using GeriCare.Api.Services; using Microsoft.AspNetCore.Mvc;
namespace GeriCare.Api.Controllers;
[ApiController,Route("api/chat")]
public class ChatController(IChatAssistant assistant):ControllerBase {
 public record ChatDto(string UserId,string Message);
 [HttpPost] public async Task<IActionResult> Send(ChatDto dto) {
   if(string.IsNullOrWhiteSpace(dto.Message)) return BadRequest();
   return Ok(new { reply=await assistant.Reply(dto.UserId,dto.Message) });
 }
}
