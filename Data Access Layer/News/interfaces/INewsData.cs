using Models.DTO.Auth;

namespace Data_Access_Layer;

public interface INewsData
{
    Task<List<PublicNewsDTO>?> GetPublicNewsAsync(int page, int items);
}
