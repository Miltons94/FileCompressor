
using FileCompress.Core.Models;
using FileCompress.Core.Enums;
using FileCompress.Core.Repository;

namespace FileCompress.Core.Services;
public class ImageStorageService
{
    public ImageData? GetImage(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path, nameof(path));
        return new ImageRepository().GetImageData(path);
    }
}