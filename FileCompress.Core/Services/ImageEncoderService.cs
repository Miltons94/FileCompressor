using FileCompress.Core.Enums;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;
using Windows.Foundation;
using FileCompress.Core.Interfaces;

namespace FileCompress.Core.Services;

public class ImageEncoderService : IImageEncoderService
{
    public async Task<IRandomAccessStream> EncodeAsync(
        SoftwareBitmap bitmap,
        ImageType imageOutType,
        ulong quality
    )
    {
        ArgumentNullException.ThrowIfNull(bitmap);

        if (quality is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quality),
                "Quality must be between 1 and 100.");
        }

        // Determine the output encoder.
        Guid encoderId = imageOutType switch
        {
            ImageType.JPG => BitmapEncoder.JpegEncoderId,
            ImageType.JPEG => BitmapEncoder.JpegEncoderId,
            ImageType.PNG => BitmapEncoder.PngEncoderId,
            ImageType.BMP => BitmapEncoder.BmpEncoderId,
            ImageType.GIF => BitmapEncoder.GifEncoderId,
            ImageType.TIFF => BitmapEncoder.TiffEncoderId,

            _ => throw new NotSupportedException(
                $"Unsupported image format: {imageOutType}")
        };

        // Create an empty output stream.
        var stream = new InMemoryRandomAccessStream();

        try
        {
            // Configure encoding options.
            var options = new BitmapPropertySet();

            if (imageOutType == ImageType.JPEG)
            {
                float normalizedQuality = Math.Clamp(quality, 1L, 100L) / 100f;
                options.Add("ImageQuality", new BitmapTypedValue(
                        normalizedQuality,
                        PropertyType.Single
                    )
                );
            }

            // Create encoder.
            var encoder = await BitmapEncoder.CreateAsync(
                encoderId,
                stream,
                options
            );

            // Supply image pixels.
            encoder.SetSoftwareBitmap(bitmap);

            // Write encoded image into stream.
            await encoder.FlushAsync();

            // Reset stream position for reading.
            stream.Seek(0);

            return stream;
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }
}