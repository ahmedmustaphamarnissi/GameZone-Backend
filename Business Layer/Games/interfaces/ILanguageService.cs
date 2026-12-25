using Models.DTO;

namespace Business_Layer;

public interface ILanguageService
{
    Task<List<LanguageDTO>?> GetAllLanguagesAsync();
}
