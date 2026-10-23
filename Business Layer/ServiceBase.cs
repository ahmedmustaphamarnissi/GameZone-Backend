using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using Microsoft.Extensions.Configuration;

namespace Business_Layer;

public class BaseService
{
    protected readonly IConfiguration _config;
    protected readonly IFileStorageService? _fileStorage;

    public BaseService(IConfiguration config, IFileStorageService? fileStorage = null)
    {
        _config = config;
        _fileStorage = fileStorage;
    }
}