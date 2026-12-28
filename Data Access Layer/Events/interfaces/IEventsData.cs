using Models.DTO;

namespace Data_Access_Layer;

public interface IEventsData
{
    Task<EventDTO?> GetEventDetailsAsync();
}
