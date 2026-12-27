
using FileCompress.Core.Models;
namespace FileCompress.Core.Services;

public class ImageFileCompressionService
{
    private readonly ImageDecoderService _decoderService;
    private readonly ImageEncoderService _encoderService;
    private readonly ImageStorageService _storageService;
    public ImageFileCompressionService()
    {
        _decoderService = new ImageDecoderService();
        _encoderService = new ImageEncoderService();
        _storageService = new ImageStorageService();
    }
    public async Task<CompressionResult> CompressImageAsync(
        ImageData imageData,
        long quality = 75
    )
    {
        if (imageData is null)
            throw new ArgumentNullException(nameof(imageData), "Invalid image data provided!");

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
            var imageStream = await _encoderService.EncodeAsync(bitmap, imageData.ImageType, quality);
            imageStream.Seek(0);

            var result = await _storageService.SaveCompressedImageAsync(imageStream, imageData);
            return result;
        }
        catch(Exception ex)
        {
            throw new Exception($"An error occured while trying to compress image, {ex.Message}");
        }
    }
}