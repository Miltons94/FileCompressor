
using FileCompress.Core.Enums;
using FileCompress.Core.Interfaces;
using FileCompress.Core.Models;
namespace FileCompress.Core.Services;

public class ImageFileCompressionService : IImageCompressionService
{
    private readonly ImageDecoderService _decoderService;
    private readonly ImageEncoderService _encoderService;
    private readonly ImageFileStorageService _storageService;
    public ImageFileCompressionService()
    {
        _decoderService = new ImageDecoderService();
        _encoderService = new ImageEncoderService();
        _storageService = new ImageFileStorageService();
    }
    public async Task<CompressionResult> CompressImageAsync(
        ImageData imageData,
        ulong quality = 75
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

        try
        {
            var bitmap = await _decoderService.DecodeAsync(imageData.Path);
            var imageStream = await _encoderService.EncodeAsync(bitmap, ImageType.JPEG, quality);

            imageStream.Seek(0);

            var result = await _storageService.SaveCompressedImageAsync(imageStream, imageData);
            return result;
        }
        catch(Exception ex)
        {
            return new CompressionResult{
                ErrorMessage = $"An error occured while trying to compress image, {ex.Message}",
                Success = false,
                Original = imageData,
                Compressed = null
            };
        };
    }
}