using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using Microsoft.Extensions.Configuration;
using Models.DTO;

namespace Business_Layer;

public class clsFeature : IFeatureService
{
    private readonly IFeatureData _featureData;

    public clsFeature(IFeatureData featureData)
    {
        _featureData = featureData;
    }

    public clsFeature(IConfiguration config) : this(new FeatureData(config))
    {
    }

    public async Task<List<FeatureDTO>?> GetAllFeaturesAsync()
    {
        var data = await _featureData.GetAllFeaturesAsync();
        if (data == null)
            throw new ArgumentException("Features are not found");
        return data;
    }
}
