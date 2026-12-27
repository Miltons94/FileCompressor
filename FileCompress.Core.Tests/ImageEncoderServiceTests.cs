using FileCompress.Core.Enums;
using FileCompress.Core.Services;
using Windows.Graphics.Imaging;
using Windows.Security.Cryptography;

namespace FileCompress.Core.Tests;

public class ImageEncoderServiceTests
{
    [Fact]
    public async Task EncodeAsync_EncodesPngAsPng()
    {
        using var bitmap = CreateTestBitmap();
        using var stream = await new ImageEncoderService()
            .EncodeAsync(bitmap, ImageType.PNG, 75);
        var signature = new byte[8];

        using (var reader = stream.AsStreamForRead())
        {
            await reader.ReadExactlyAsync(signature);
        }

        Assert.Equal(
            new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 },
            signature);
    }

    [Fact]
    public async Task EncodeAsync_PngPreservesPixelValues()
    {
        using var bitmap = CreateTestBitmap();
        var expectedPixels = CreateTestPixels();
        using var encodedStream = await new ImageEncoderService()
            .EncodeAsync(bitmap, ImageType.PNG, 75);
        encodedStream.Seek(0);
        var decoder = await BitmapDecoder.CreateAsync(encodedStream);
        using var decodedBitmap = await decoder.GetSoftwareBitmapAsync(
            BitmapPixelFormat.Bgra8,
            BitmapAlphaMode.Premultiplied);
        var pixelBuffer = CryptographicBuffer.CreateFromByteArray(
            new byte[expectedPixels.Length]);
        decodedBitmap.CopyToBuffer(pixelBuffer);
        CryptographicBuffer.CopyToByteArray(pixelBuffer, out var actualPixels);

        Assert.Equal(expectedPixels, actualPixels);
    }

    [Fact]
    public async Task EncodeAsync_LowerJpegQualityProducesSmallerOutput()
    {
        using var bitmap = CreateTestBitmap();
        var encoder = new ImageEncoderService();
        using var lowQuality = await encoder.EncodeAsync(
            bitmap,
            ImageType.JPEG,
            25);
        using var highQuality = await encoder.EncodeAsync(
            bitmap,
            ImageType.JPEG,
            95);

        Assert.True(lowQuality.Size < highQuality.Size);
    }

    private static SoftwareBitmap CreateTestBitmap()
    {
        var pixels = CreateTestPixels();
        return SoftwareBitmap.CreateCopyFromBuffer(
            CryptographicBuffer.CreateFromByteArray(pixels),
            BitmapPixelFormat.Bgra8,
            192,
            192);
    }

    private static byte[] CreateTestPixels()
    {
        const int width = 192;
        const int height = 192;
        var pixels = new byte[width * height * 4];
        var random = new Random(42);

        for (var i = 0; i < pixels.Length; i += 4)
        {
            pixels[i] = (byte)random.Next(256);
            pixels[i + 1] = (byte)random.Next(256);
            pixels[i + 2] = (byte)random.Next(256);
            pixels[i + 3] = 255;
        }

        return pixels;
    }
}
