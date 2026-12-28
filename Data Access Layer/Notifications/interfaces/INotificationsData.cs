using Models.Data.enums;
using Models.DTO;

namespace Data_Access_Layer;

public interface INotificationsData
{
    Task<NavbarStateDTO?> GetNavbarStateAsync(int userId);
    Task<bool?> ReadUserNotificationsAsync(int userId);
    Task<NotificationsResponseDTO?> GetUserNotificationsAsync(int userId, int pageNumber, int pageSize);
    Task<bool> NotificateUserAsync(int userId, enNotificationType notificationType, string relatedName);
    Task<bool> CreateUserNotificationAsync(int userId, enNotificationType notificationType, string title, string body);
}
