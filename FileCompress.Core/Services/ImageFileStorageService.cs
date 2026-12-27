
using FileCompress.Core.Models;
using FileCompress.Core.Enums;
using FileCompress.Core.Repository;
using Windows.Storage.Streams;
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
        string? outPath = null,
        ImageType? outputFormat = null)
    {
        ArgumentNullException.ThrowIfNull(imageStream);
        ArgumentNullException.ThrowIfNull(imageData);

        string? temporaryPath = null;
        try
        {
            var outputExtension = outputFormat.HasValue
                ? GetExtension(outputFormat.Value)
                : imageData.Extension;

            if (outPath is null)
            {
                var directory = Path.GetDirectoryName(imageData.Path)
                    ?? Environment.CurrentDirectory;
                var name = Path.GetFileNameWithoutExtension(imageData.Name);
                var timestamp = DateTime.Now.ToString(
                    "yyyyMMdd-HHmmss-fff",
                    CultureInfo.InvariantCulture);

                outPath = Path.Combine(
                    directory,
                    $"{name}-compressed-{timestamp}{outputExtension}");
            }

            ArgumentException.ThrowIfNullOrWhiteSpace(outPath);

            if (outputFormat.HasValue &&
                !HasMatchingExtension(outPath, outputFormat.Value))
            {
                throw new ArgumentException(
                    $"The output path extension must match {outputFormat.Value}.",
                    nameof(outPath));
            }

            var fullOutputPath = Path.GetFullPath(outPath);
            ValidatePathCharacters(fullOutputPath);
            var destinationDirectory = Path.GetDirectoryName(fullOutputPath)
                ?? Environment.CurrentDirectory;
            Directory.CreateDirectory(destinationDirectory);
            temporaryPath = Path.Combine(
                destinationDirectory,
                $".filecompress-{Guid.NewGuid():N}.tmp");

            imageStream.Seek(0);
            await using (var destination = new FileStream(
                temporaryPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                useAsync: true))
            {
                using var source = imageStream.AsStreamForRead();
                await source.CopyToAsync(destination);
                await destination.FlushAsync();
            }

            File.Move(temporaryPath, fullOutputPath);
            temporaryPath = null;

            var compressedExtension = Path.GetExtension(fullOutputPath);
            return new CompressionResult
            {
                Original = imageData,
                Compressed = new ImageData
                {
                    Name = Path.GetFileNameWithoutExtension(fullOutputPath),
                    Path = fullOutputPath,
                    Extension = compressedExtension,
                    ImageType = outputFormat ?? imageData.ImageType,
                    SizeInBytes = (ulong)new FileInfo(fullOutputPath).Length
                },
                ErrorMessage = null,
                Success = true
            };
        }
        finally
        {
            imageStream.Dispose();
            if (temporaryPath is not null && File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    private static string GetExtension(ImageType imageType) =>
        imageType switch
        {
            ImageType.JPG or ImageType.JPEG => ".jpg",
            ImageType.PNG => ".png",
            ImageType.TIFF => ".tiff",
            ImageType.GIF => ".gif",
            ImageType.BMP => ".bmp",
            _ => throw new NotSupportedException(
                $"Unsupported image format: {imageType}")
        };

    private static bool HasMatchingExtension(string path, ImageType imageType)
    {
        var extension = Path.GetExtension(path);
        return imageType switch
        {
            ImageType.JPG or ImageType.JPEG =>
                extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
                extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase),
            ImageType.PNG => extension.Equals(".png", StringComparison.OrdinalIgnoreCase),
            ImageType.TIFF =>
                extension.Equals(".tif", StringComparison.OrdinalIgnoreCase) ||
                extension.Equals(".tiff", StringComparison.OrdinalIgnoreCase),
            ImageType.GIF => extension.Equals(".gif", StringComparison.OrdinalIgnoreCase),
            ImageType.BMP => extension.Equals(".bmp", StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }

    private static void ValidatePathCharacters(string path)
    {
        var root = Path.GetPathRoot(path) ?? string.Empty;
        var pathWithoutRoot = path[root.Length..];
        foreach (var segment in pathWithoutRoot.Split(
                     Path.DirectorySeparatorChar,
                     Path.AltDirectorySeparatorChar))
        {
            if (segment.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                throw new ArgumentException(
                    "The output path contains invalid characters.",
                    nameof(path));
            }
        }
    }
}