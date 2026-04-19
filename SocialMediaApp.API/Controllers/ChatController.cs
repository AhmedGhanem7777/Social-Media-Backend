using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.Chat;
using SocialMediaApp.Application.Abstraction.Contracts.LoggedInUserService;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Chat;
using SocialMediaApp.Core.Entities._Common.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController(IChatService _chatService) : BaseController
    {
        [HttpPost("send")]
        [SwaggerOperation(Summary = "Send a message", Description = "Sends a chat message to another user.")]
        [SwaggerResponse(200, "Message sent successfully", typeof(Result))]
        [SwaggerResponse(400, "Invalid input", typeof(Result))]
        [SwaggerResponse(404, "User not found", typeof(Result))]
        public async Task<ActionResult<Result>> SendMessage([FromBody] SendMessageRequest dto)
        {
            var result = await _chatService.SendMessageAsync(User, dto);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("conversation")]
        [SwaggerOperation(Summary = "Get conversation", Description = "Retrieves paginated messages between the current user and another user.")]
        [SwaggerResponse(200, "Conversation retrieved successfully", typeof(Result))]
        [SwaggerResponse(404, "User not found", typeof(Result))]
        public async Task<ActionResult<Result>> GetConversation([FromQuery] string id, [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _chatService.GetConversationAsync(User, id, pageIndex, pageSize);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("chat-list")]
        [SwaggerOperation(Summary = "Get chat list", Description = "Retrieves the list of conversations for the current user.")]
        [SwaggerResponse(200, "Chat list retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetChatList()
        {
            var result = await _chatService.GetChatListAsync(User);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("all-conversations")]
        [SwaggerOperation(Summary = "Get all conversations", Description = "Retrieves the list of all conversations for the current user, including friends with no message history.")]
        [SwaggerResponse(200, "All conversations retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetAllConversation()
        {
            var result = await _chatService.GetAllConversationAsync(User);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPost("mark-read/{id}")]
        [SwaggerOperation(Summary = "Mark messages as read", Description = "Marks all messages from a specific sender as read.")]
        [SwaggerResponse(200, "Messages marked as read", typeof(Result))]
        public async Task<ActionResult<Result>> MarkAsRead(string id)
        {
            var result = await _chatService.MarkAsReadAsync(id, User);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpDelete("message/{id}")]
        [SwaggerOperation(Summary = "Delete a message", Description = "Soft deletes a message. Only the sender can delete their own messages.")]
        [SwaggerResponse(200, "Message deleted successfully", typeof(Result))]
        [SwaggerResponse(403, "Forbidden — not the message sender", typeof(Result))]
        [SwaggerResponse(404, "Message not found", typeof(Result))]
        public async Task<ActionResult<Result>> DeleteMessage(Guid id)
        {
            var result = await _chatService.DeleteMessageAsync(id, User);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPost("react")]
        [SwaggerOperation(Summary = "React to a message", Description = "Adds or toggles a reaction on a message.")]
        [SwaggerResponse(200, "Reaction updated successfully", typeof(Result))]
        [SwaggerResponse(400, "Invalid reaction type", typeof(Result))]
        [SwaggerResponse(404, "Message not found", typeof(Result))]
        public async Task<ActionResult<Result>> ReactToMessage([FromQuery] Guid messageId, [FromQuery] ReactionType reactionType)
        {
            var result = await _chatService.ReactToMessageAsync(User, messageId, reactionType);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
