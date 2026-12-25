using Models.DTO;

namespace Business_Layer;

public interface IDevicesService
{
    Task<List<DevicesDTO>?> getAllDevicesAsync();
}
