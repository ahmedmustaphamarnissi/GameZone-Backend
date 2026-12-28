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

public class clsNotifications : INotificationsService
{
    private readonly INotificationsData _notificationsData;

    public clsNotifications(INotificationsData notificationsData)
    {
        _notificationsData = notificationsData;
    }

    public async Task<NavbarStateDTO?> GetNavbarStateAsync(int userId)
    {
        return await _notificationsData.GetNavbarStateAsync(userId);
    }

    public async Task<bool?> ReadUserNotificationsAsync(int userId)
    {
        return await _notificationsData.ReadUserNotificationsAsync(userId);
    }
    public async Task<NotificationsResponseDTO?> GetUserNotificationsAsync
        (int userId, int pageNumber, int pageSize)
    {
        return await _notificationsData.GetUserNotificationsAsync(userId, pageNumber, pageSize);
    }
}
