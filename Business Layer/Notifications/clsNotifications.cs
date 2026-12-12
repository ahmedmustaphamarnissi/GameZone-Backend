using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using Microsoft.Extensions.Configuration;
using Models.DTO;
using static Business_Layer.clsNotifications;

namespace Business_Layer;

public class clsNotifications : BaseService
{
   
    public clsNotifications(IConfiguration config, IFileStorageService? fileStorage = null)
        : base(config, fileStorage)
    {
    }

    public async Task<NavbarStateDTO?> GetNavbarStateAsync(int userId)
    {
        return await new Data_Access_Layer.NotificationsData(_config, _fileStorage).GetNavbarStateAsync(userId);
    }

    public async Task<bool?> ReadUserNotificationsAsync(int userId)
    {
        return await new Data_Access_Layer.NotificationsData(_config, _fileStorage).ReadUserNotificationsAsync(userId);
    }
    public async Task<NotificationsResponseDTO?> GetUserNotificationsAsync
        (int userId, int pageNumber, int pageSize)
    {
        return await new Data_Access_Layer.NotificationsData(_config, _fileStorage).
            GetUserNotificationsAsync(userId, pageNumber, pageSize);
    }
}
