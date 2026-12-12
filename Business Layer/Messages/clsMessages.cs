using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using Microsoft.Extensions.Configuration;
using Models.DTO;

namespace Business_Layer;

public class clsMessages : BaseService
{
    public clsMessages(IConfiguration config, IFileStorageService? fileStorage = null)
        : base(config, fileStorage)
    {
    }


    public async Task<MessagesDTO> GetMessagesAsync(int currentUserId, int pageNumber)
    {
        return await new Data_Access_Layer.MessagesData(_config, _fileStorage).GetMessagesAsync(currentUserId, pageNumber);
    }
    public async Task<ConversationDTO> GetMessagesAsync(
    int currentUserId,
    int userId,
    int pageNumber)
    {
        return await new Data_Access_Layer.MessagesData(_config, _fileStorage).GetMessagesAsync(currentUserId, userId, pageNumber);
    }

    public async Task<bool> ReadUserMessages(int currentUserId, int userId)
    {
        return await new Data_Access_Layer.MessagesData(_config, _fileStorage).ReadUserMessages(currentUserId, userId);
    }

    public async Task<bool> CeckIfTheUserIsTheSender(int currentUserId, int messageId)
    {
        return await new Data_Access_Layer.MessagesData(_config, _fileStorage).CeckIfTheUserIsTheSender(currentUserId, messageId);
    }

    public async Task<bool?> RemoveUserMessageAsync(RemoveMessageDTO request)
    {
        return await new Data_Access_Layer.MessagesData(_config, _fileStorage).RemoveUserMessageAsync(request);
    }

    public async Task<bool> SendMessageAsync(int currentUserId, SendMessageDTO request)
    {
        return await new Data_Access_Layer.MessagesData(_config, _fileStorage).SendMessageAsync(currentUserId, request);
    }
}
