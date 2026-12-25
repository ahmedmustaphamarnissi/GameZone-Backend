using Models.DTO;

namespace Business_Layer;

public interface IFeatureService
{
    Task<List<FeatureDTO>?> GetAllFeaturesAsync();
}
