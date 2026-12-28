using Models.DTO;

namespace Business_Layer;

public interface INotificationsService
{
    Task<NavbarStateDTO?> GetNavbarStateAsync(int userId);
    Task<bool?> ReadUserNotificationsAsync(int userId);
    Task<NotificationsResponseDTO?> GetUserNotificationsAsync(int userId, int pageNumber, int pageSize);
}
