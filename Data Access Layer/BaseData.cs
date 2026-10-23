using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameZoneBack.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Data_Access_Layer;

public class BaseData
{
    protected readonly IConfiguration _config;
    protected readonly IFileStorageService? _fileStorage;

    public BaseData(IConfiguration config, IFileStorageService? fileStorage = null)
    {
        _config = config;
        _fileStorage = fileStorage;
    }

    protected GameMarketplaceContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<GameMarketplaceContext>()
            .UseSqlServer(_config.GetConnectionString("DefaultConnection"))
            .Options;

        return new GameMarketplaceContext(options);
    }

    /// <summary>
    /// Returns a pre-signed URL for the stored picture path.
    /// Returns null when path is null or the storage service is unavailable.
    /// </summary>
    protected string? ToFilebaseUrl(string? path)
        => _fileStorage?.GetPresignedUrl(path);
}
