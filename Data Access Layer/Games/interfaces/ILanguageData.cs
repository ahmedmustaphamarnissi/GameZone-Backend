using Models.DTO;

namespace Data_Access_Layer;

public interface ILanguageData
{
    Task<List<LanguageDTO>?> GetAllLanguagesAsync();
}
