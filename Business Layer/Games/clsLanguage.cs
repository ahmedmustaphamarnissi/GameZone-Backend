using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using Microsoft.Extensions.Configuration;
using Models.DTO;

namespace Business_Layer;

public class clsLanguage : ILanguageService
{
    private readonly ILanguageData _languageData;

    public clsLanguage(ILanguageData languageData)
    {
        _languageData = languageData;
    }


    public async Task<List<LanguageDTO>?> GetAllLanguagesAsync()
    {
        var data = await _languageData.GetAllLanguagesAsync();
        if (data == null)
            throw new ArgumentException("Languages are not found");
        return data;
    }
}
