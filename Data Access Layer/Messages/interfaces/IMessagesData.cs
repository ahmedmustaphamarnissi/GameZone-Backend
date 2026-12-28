using Models.DTO;

namespace Data_Access_Layer;

public interface IMessagesData
{
    Task<MessagesDTO> GetMessagesAsync(int currentUserId, int pageNumber);
    Task<ConversationDTO> GetMessagesAsync(int currentUserId, int userId, int pageNumber);
    Task<bool> ReadUserMessages(int currentUserId, int userId);
    Task<bool> CeckIfTheUserIsTheSender(int currentUserId, int messageId);
    Task<bool?> RemoveUserMessageAsync(RemoveMessageDTO request);
    Task<bool> SendMessageAsync(int currentUserId, SendMessageDTO request);
}
