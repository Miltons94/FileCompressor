
using FileCompress.Core.Models;
using Windows.Storage.Streams;
namespace FileCompress.Core.Services;

public class ImageFileCompressionService
{
    private readonly ImageDecoderService _decoderService;
    private readonly ImageEncoderService _encoderService;
    public ImageFileCompressionService(ImageEncoderService encoderService, ImageDecoderService decoderService)
    {
        _decoderService = decoderService;
        _encoderService = encoderService;
    }
    public async Task<IRandomAccessStream> CompressImageAsync(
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
            return await _encoderService.EncodeAsync(bitmap, imageData.ImageType, quality);
        }
        catch(Exception ex)
        {
            throw new Exception($"An error occured while trying to compress image, {ex.Message}");
        }
    }
}