namespace Data_Access_Layer;

public interface IFileStorageService
{
    /// <summary>
    /// Generates a time-limited pre-signed URL for a private Filebase object.
    /// Returns null if objectKey is null or empty.
    /// </summary>
    string? GetPresignedUrl(string? objectKey);
}
