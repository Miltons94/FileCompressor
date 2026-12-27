using FileCompress.Core.Enums;
using FileCompress.Core.Repository;
using FileCompress.Core.Services;
using Windows.Graphics.Imaging;
using Windows.Security.Cryptography;

namespace FileCompress.Core.Tests;

public class ImageCompressionIntegrationTests
{
    [Fact]
    public async Task CompressImageAsync_ConvertsToRequestedFormatWithoutChangingSource()
    {
        var directory = CreateTempDirectory();
        var inputPath = Path.Combine(directory, "source.png");
        var outputPath = Path.Combine(directory, "converted.jpg");

        try
        {
            using var bitmap = CreateTestBitmap();
            var pngStream = await new ImageEncoderService().EncodeAsync(
                bitmap,
                ImageType.PNG,
                75);
            using (var reader = pngStream.AsStreamForRead())
            await using (var file = File.Create(inputPath))
            {
                await reader.CopyToAsync(file);
            }

            var originalBytes = await File.ReadAllBytesAsync(inputPath);
            var image = new ImageRepository().GetImageData(inputPath)!;
            var result = await new ImageFileCompressionService()
                .CompressImageAsync(
                    image,
                    outputFormat: ImageType.JPEG,
                    outputPath: outputPath);

            Assert.True(result.Success, result.ErrorMessage);
            Assert.NotNull(result.Compressed);
            Assert.Equal(originalBytes, await File.ReadAllBytesAsync(inputPath));
            Assert.Equal(outputPath, result.Compressed.Path);
            Assert.Equal(".jpg", result.Compressed.Extension);
            Assert.Equal(ImageType.JPEG, result.Compressed.ImageType);
            Assert.Equal(
                (ulong)new FileInfo(outputPath).Length,
                result.Compressed.SizeInBytes);

            var compressedHeader = new byte[2];
            using var compressedFile = File.OpenRead(outputPath);
            await compressedFile.ReadExactlyAsync(compressedHeader);
            Assert.Equal(new byte[] { 0xff, 0xd8 }, compressedHeader);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static SoftwareBitmap CreateTestBitmap()
    {
        const int width = 256;
        const int height = 256;
        var pixels = new byte[width * height * 4];
        var random = new Random(2026);

        for (var i = 0; i < pixels.Length; i += 4)
        {
            pixels[i] = (byte)random.Next(256);
            pixels[i + 1] = (byte)random.Next(256);
            pixels[i + 2] = (byte)random.Next(256);
            pixels[i + 3] = 255;
        }

        return SoftwareBitmap.CreateCopyFromBuffer(
            CryptographicBuffer.CreateFromByteArray(pixels),
            BitmapPixelFormat.Bgra8,
            width,
            height);
    }

    private static string CreateTempDirectory()
    {
        var directory = Path.Combine(
            Path.GetTempPath(),
            $"{nameof(ImageCompressionIntegrationTests)}-{Guid.NewGuid():N}");

        Directory.CreateDirectory(directory);
        return directory;
    }
}
