using Models.DTO;

namespace Data_Access_Layer;

public interface IFeatureData
{
    Task<List<FeatureDTO>?> GetAllFeaturesAsync();
}
