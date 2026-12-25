using Models.DTO;

namespace Data_Access_Layer;

public interface IDevicesData
{
    Task<List<DevicesDTO>?> getAllDevicesAsync();
}
