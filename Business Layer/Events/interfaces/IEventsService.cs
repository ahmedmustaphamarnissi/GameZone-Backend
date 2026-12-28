using Models.DTO;

namespace Business_Layer;

public interface IEventsService
{
    Task<EventDTO> GetEventDetails();
}
