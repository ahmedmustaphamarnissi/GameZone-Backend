using Data_Access_Layer;
using Microsoft.Extensions.Configuration;
using Models.DTO;

namespace Business_Layer;

public class clsDevices : IDevicesService
{
    private readonly IDevicesData _devicesData;

    public clsDevices(IDevicesData devicesData)
    {
        _devicesData = devicesData;
    }

    public async Task<List<DevicesDTO>?> getAllDevicesAsync()
    {
        var data = await _devicesData.getAllDevicesAsync();
        if (data == null)
            throw new ArgumentException("Devices are not found");
        return data;
    }
}
