using FileCompress.Core.Interfaces;
using FileCompress.Core.Models;
using Windows.Graphics.Imaging;
using Windows.Storage;

namespace FileCompress.Core.Services;
public class ImageDecoderService : IImageDecoderService
{
    public async Task<SoftwareBitmap> DecodeAsync(string imagePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(imagePath, nameof(imagePath));
        var file = await StorageFile.GetFileFromPathAsync(imagePath);
        
        using var stream = await file.OpenReadAsync();
        var decoder = await BitmapDecoder.CreateAsync(stream);
        return await decoder.GetSoftwareBitmapAsync();
    }
}