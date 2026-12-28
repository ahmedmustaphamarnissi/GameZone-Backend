using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using Microsoft.Extensions.Configuration;
using Models.DTO;

namespace Business_Layer;

public class clsMessages : IMessagesService
{
    private readonly IMessagesData _messagesData;

    public clsMessages(IMessagesData messagesData)
    {
        _messagesData = messagesData;
    }

    public async Task<MessagesDTO> GetMessagesAsync(int currentUserId, int pageNumber)
    {
        return await _messagesData.GetMessagesAsync(currentUserId, pageNumber);
    }
    public async Task<ConversationDTO> GetMessagesAsync(
    int currentUserId,
    int userId,
    int pageNumber)
    {
        return await _messagesData.GetMessagesAsync(currentUserId, userId, pageNumber);
    }

    public async Task<bool> ReadUserMessages(int currentUserId, int userId)
    {
        return await _messagesData.ReadUserMessages(currentUserId, userId);
    }

    public async Task<bool> CeckIfTheUserIsTheSender(int currentUserId, int messageId)
    {
        return await _messagesData.CeckIfTheUserIsTheSender(currentUserId, messageId);
    }

    public async Task<bool?> RemoveUserMessageAsync(RemoveMessageDTO request)
    {
        return await _messagesData.RemoveUserMessageAsync(request);
    }

    public async Task<bool> SendMessageAsync(int currentUserId, SendMessageDTO request)
    {
        return await _messagesData.SendMessageAsync(currentUserId, request);
    }
}
