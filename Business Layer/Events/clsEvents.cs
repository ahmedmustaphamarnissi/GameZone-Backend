using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using Models.DTO;

namespace Business_Layer;

public class clsEvents : IEventsService
{
    private readonly IEventsData _eventsData;

    public clsEvents(IEventsData eventsData)
    {
        _eventsData = eventsData;
    }

    public async Task<EventDTO> GetEventDetails()
    {
        var data = await _eventsData.GetEventDetailsAsync();
        if (data == null)
            throw new ArgumentException("Not found any event active now");
        return data;
    }
}
