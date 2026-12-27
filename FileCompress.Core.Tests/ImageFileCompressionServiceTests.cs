using FileCompress.Core.Models;
using FileCompress.Core.Services;
using FileCompress.Core.Enums;
using FileCompress.Core.Interfaces;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace FileCompress.Core.Tests;

public class ImageFileCompressionServiceTests
{
    [Theory]
    [InlineData(ImageType.JPEG)]
    [InlineData(ImageType.PNG)]
    public async Task CompressImageAsync_EncodesInTheOriginalFormat(ImageType imageType)
    {
        var decoder = new FakeDecoderService();
        var encoder = new FakeEncoderService();
        var storage = new FakeStorageService();
        var service = new ImageFileCompressionService(decoder, encoder, storage);
        var image = CreateImageData(imageType, declaredSize: 1);

        try
        {
            var result = await service.CompressImageAsync(image);

            Assert.True(result.Success);
            Assert.Equal(imageType, encoder.EncodedType);
            Assert.Equal(1, storage.SaveCount);
            Assert.Equal(100UL, result.Original.SizeInBytes);
        }
        finally
        {
            File.Delete(image.Path);
        }
    }

    [Theory]
    [InlineData(100UL)]
    [InlineData(101UL)]
    public async Task CompressImageAsync_DoesNotSaveWhenEncodedImageIsNotSmaller(
        ulong encodedSize)
    {
        var decoder = new FakeDecoderService();
        var encoder = new FakeEncoderService(encodedSize);
        var storage = new FakeStorageService();
        var service = new ImageFileCompressionService(decoder, encoder, storage);
        var image = CreateImageData(ImageType.PNG, declaredSize: 1);

        try
        {
            var result = await service.CompressImageAsync(image);

            Assert.False(result.Success);
            Assert.Equal(
                "Compression would not reduce the image size.",
                result.ErrorMessage);
            Assert.Equal(0, storage.SaveCount);
            Assert.Equal(100UL, result.Original.SizeInBytes);
        }
        finally
        {
            File.Delete(image.Path);
        }
    }

    [Fact]
    public async Task CompressImageAsync_UsesRequestedOutputFormat()
    {
        var decoder = new FakeDecoderService();
        var encoder = new FakeEncoderService();
        var storage = new FakeStorageService();
        var service = new ImageFileCompressionService(decoder, encoder, storage);
        var image = CreateImageData(ImageType.PNG);

        try
        {
            var result = await service.CompressImageAsync(
                image,
                outputFormat: ImageType.JPEG);

            Assert.True(result.Success);
            Assert.Equal(ImageType.JPEG, encoder.EncodedType);
            Assert.Equal(ImageType.JPEG, storage.SavedFormat);
        }
        finally
        {
            File.Delete(image.Path);
        }
    }

    [Theory]
    [InlineData(0UL)]
    [InlineData(101UL)]
    public async Task CompressImageAsync_ThrowsForQualityOutsideRange(ulong quality)
    {
        var image = new ImageData
        {
            Name = "image.jpg",
            Path = "image.jpg",
            Extension = ".jpg"
        };

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => new ImageFileCompressionService()
                .CompressImageAsync(image, quality));
    }

    [Fact]
    public async Task CompressImageAsync_ThrowsForNullImage()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => new ImageFileCompressionService()
                .CompressImageAsync(null!));
    }

    private static ImageData CreateImageData(
        ImageType imageType,
        ulong declaredSize = 100)
    {
        var extension = imageType == ImageType.PNG ? ".png" : ".jpg";
        var path = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid():N}{extension}");
        File.WriteAllBytes(path, new byte[100]);

        return new ImageData
        {
            Name = Path.GetFileName(path),
            Path = path,
            Extension = extension,
            ImageType = imageType,
            SizeInBytes = declaredSize
        };
    }

    private sealed class FakeDecoderService : IImageDecoderService
    {
        public Task<SoftwareBitmap> DecodeAsync(string inputPath) =>
            Task.FromResult(new SoftwareBitmap(BitmapPixelFormat.Bgra8, 1, 1));
    }

    private sealed class FakeEncoderService(ulong encodedSize = 10)
        : IImageEncoderService
    {
        public ImageType? EncodedType { get; private set; }

        public Task<IRandomAccessStream> EncodeAsync(
            SoftwareBitmap bitmap,
            ImageType imageType,
            ulong quality)
        {
            EncodedType = imageType;
            var stream = new InMemoryRandomAccessStream();
            stream.Size = encodedSize;
            return Task.FromResult<IRandomAccessStream>(stream);
        }
    }

    private sealed class FakeStorageService : IImageFileStorageService
    {
        public int SaveCount { get; private set; }
        public ImageType? SavedFormat { get; private set; }

        public ImageData? GetImage(string filePath) =>
            throw new NotSupportedException();

        public Task<CompressionResult> SaveCompressedImageAsync(
            IRandomAccessStream inputStream,
            ImageData imageData,
            string? outPath,
            ImageType? outputFormat)
        {
            SaveCount++;
            SavedFormat = outputFormat;
            inputStream.Dispose();
            return Task.FromResult(new CompressionResult
            {
                Original = imageData,
                Success = true,
                Compressed = new ImageData()
            });
        }
    }
}
