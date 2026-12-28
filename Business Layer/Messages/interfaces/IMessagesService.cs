using Models.DTO;

namespace Business_Layer;

public interface IMessagesService
{
    Task<MessagesDTO> GetMessagesAsync(int currentUserId, int pageNumber);
    Task<ConversationDTO> GetMessagesAsync(int currentUserId, int userId, int pageNumber);
    Task<bool> ReadUserMessages(int currentUserId, int userId);
    Task<bool> CeckIfTheUserIsTheSender(int currentUserId, int messageId);
    Task<bool?> RemoveUserMessageAsync(RemoveMessageDTO request);
    Task<bool> SendMessageAsync(int currentUserId, SendMessageDTO request);
}
