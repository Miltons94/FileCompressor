
using FileCompress.Core.Enums;
using FileCompress.Core.Interfaces;
using FileCompress.Core.Models;
using Windows.Storage.Streams;

namespace FileCompress.Core.Services;

public class ImageFileCompressionService : IImageCompressionService
{
    private readonly IImageDecoderService _decoderService;
    private readonly IImageEncoderService _encoderService;
    private readonly IImageFileStorageService _storageService;

    public ImageFileCompressionService()
        : this(
            new ImageDecoderService(),
            new ImageEncoderService(),
            new ImageFileStorageService())
    {
    }

    public ImageFileCompressionService(
        IImageDecoderService decoderService,
        IImageEncoderService encoderService,
        IImageFileStorageService storageService)
    {
        _decoderService = decoderService
            ?? throw new ArgumentNullException(nameof(decoderService));
        _encoderService = encoderService
            ?? throw new ArgumentNullException(nameof(encoderService));
        _storageService = storageService
            ?? throw new ArgumentNullException(nameof(storageService));
    }

    public async Task<CompressionResult> CompressImageAsync(
        ImageData imageData,
        ulong quality = 75,
        ImageType? outputFormat = null,
        string? outputPath = null
    )
    {
        ArgumentNullException.ThrowIfNull(imageData);

        //validate the image quality
        if (quality is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quality),
                "Quality must be between 1 and 100.");
        }

        var original = imageData;
        IRandomAccessStream? imageStream = null;
        try
        {
            var sourceFile = new FileInfo(imageData.Path);
            original = new ImageData
            {
                Name = imageData.Name,
                Path = imageData.Path,
                Extension = imageData.Extension,
                ImageType = imageData.ImageType,
                SizeInBytes = (ulong)sourceFile.Length
            };

            var outputType = (outputFormat ?? imageData.ImageType) switch
            {
                ImageType.JPG or ImageType.JPEG => ImageType.JPEG,
                ImageType.PNG => ImageType.PNG,
                ImageType.TIFF => ImageType.TIFF,
                ImageType.GIF => ImageType.GIF,
                ImageType.BMP => ImageType.BMP,
                _ => throw new NotSupportedException(
                    $"Unsupported image format: {outputFormat ?? imageData.ImageType}")
            };

            using var bitmap = await _decoderService.DecodeAsync(original.Path);
            imageStream = await _encoderService.EncodeAsync(
                bitmap,
                outputType,
                quality);

            if (imageStream.Size >= original.SizeInBytes)
            {
                imageStream.Dispose();
                imageStream = null;
                return new CompressionResult
                {
                    Original = original,
                    Success = false,
                    ErrorMessage = "Compression would not reduce the image size."
                };
            }

            imageStream.Seek(0);
            var streamToSave = imageStream;
            imageStream = null;
            var result = await _storageService.SaveCompressedImageAsync(
                streamToSave,
                original,
                outputPath,
                outputType);
            return result;
        }
        catch (Exception ex)
        {
            imageStream?.Dispose();
            return new CompressionResult
            {
                ErrorMessage = $"An error occurred while trying to compress the image: {ex.Message}",
                Success = false,
                Original = original,
                Compressed = null
            };
        }
    }
}