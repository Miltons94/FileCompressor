
using FileCompress.Core.Models;
using FileCompress.Core.Enums;
using FileCompress.Core.Repository;
using Windows.Storage.Streams;

namespace FileCompress.Core.Services;
public class ImageStorageService
{
    public ImageData? GetImage(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path, nameof(path));
        return new ImageRepository().GetImageData(path);
    }

    public Task<CompressionResult> SaveCompressedImageAsync(IRandomAccessStream imageStream)
    {
        if (imageStream == null)
            throw new ArgumentNullException(nameof(imageStream), "Invalid image stream!");

        return null;
    }
}