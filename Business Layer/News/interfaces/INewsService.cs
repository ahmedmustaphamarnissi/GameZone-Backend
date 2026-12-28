using Models.DTO;
using Models.DTO.Auth;

namespace Business_Layer;

public interface INewsService
{
    Task<List<PublicNewsDTO>?> GetPublicNews(int page, int items);
    Task<UserCommunityDTO?> GetUserCommunityAsync(int userId);
}
