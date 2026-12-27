
using FileCompress.Core.Models;
using FileCompress.Core.Enums;
using FileCompress.Core.Repository;
using Windows.Storage.Streams;
using System.Drawing;
using System.IO;
using System.Globalization;
using FileCompress.Core.Interfaces;
namespace FileCompress.Core.Services;
public class ImageFileStorageService : IImageFileStorageService
{
    private readonly ImageRepository _imageRepo;
    public ImageFileStorageService()
    {
        _imageRepo = new ImageRepository();
    }
    public ImageData? GetImage(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path, nameof(path));
        return _imageRepo.GetImageData(path);
    }

    public async Task<CompressionResult> SaveCompressedImageAsync(
    IRandomAccessStream imageStream,
    ImageData imageData,
    string? outPath = null)
    {
        ArgumentNullException.ThrowIfNull(imageStream);
        ArgumentNullException.ThrowIfNull(imageData);

        // Generate a destination path if one wasn't provided.
        if (outPath is null)
        {
            var directory = Path.GetDirectoryName(imageData.Path)
                ?? Environment.CurrentDirectory;

            var name = Path.GetFileNameWithoutExtension(imageData.Name);

            var timestamp = DateTime.Now.ToString(
                "yyyyMMdd-HHmmss-fff",
                CultureInfo.InvariantCulture
            );

            outPath = Path.Combine(
                directory,
                $"{name}-compressed-{timestamp}{imageData.Extension}"
            );
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(outPath);

        var destinationDirectory = Path.GetDirectoryName(
            Path.GetFullPath(outPath)
        );

        if (!string.IsNullOrEmpty(destinationDirectory))
        {
            Directory.CreateDirectory(destinationDirectory);
        }

        // Rewind the stream before reading.
        imageStream.Seek(0);

        // Open destination file.
        await using var destination = new FileStream(
            outPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true
        );

        // Convert WinRT stream into a .NET Stream.
        // This method takes ownership of the supplied image stream.
        using var source = imageStream.AsStreamForRead();

        // Copy encoded image data to disk.
        await source.CopyToAsync(destination);

        await destination.FlushAsync();
        var compressedFileName = Path.GetFileNameWithoutExtension(destination.Name);
        var compressionResult = new CompressionResult
        {
            Original = imageData,
            Compressed = new ImageData
            {
                Name = compressedFileName,
                Path = destination.Name,
                Extension = imageData.Extension,
                SizeInBytes = imageStream.Size,
            },
            ErrorMessage = null,
            Success = true
        };
        return compressionResult;
    }
}