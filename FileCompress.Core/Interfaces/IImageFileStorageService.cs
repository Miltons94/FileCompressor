
using FileCompress.Core.Enums;
using FileCompress.Core.Models;
using Windows.Storage.Streams;

namespace FileCompress.Core.Interfaces;
public interface IImageFileStorageService
{
    ImageData? GetImage(string filePath);
    Task<CompressionResult> SaveCompressedImageAsync(
        IRandomAccessStream inputStream,
        ImageData imageData,
        string? outPath,
        ImageType? outputFormat = null
    );
}