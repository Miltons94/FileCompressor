using FileCompress.Core.Models;
using FileCompress.Core.Services;
using Windows.Storage.Streams;

namespace FileCompress.Core.Tests;

public class ImageFileStorageServiceTests
{
    [Fact]
    public async Task SaveCompressedImageAsync_WritesBytesAndReturnsResult()
    {
        var directory = CreateTempDirectory();
        var outPath = Path.Combine(directory, "compressed.jpg");
        var bytes = new byte[] { 10, 20, 30, 40 };
        var stream = new InMemoryRandomAccessStream();

        var writer = stream.AsStreamForWrite();
        await writer.WriteAsync(bytes);
        await writer.FlushAsync();

        var image = new ImageData
        {
            Name = "original.jpg",
            Path = Path.Combine(directory, "original.jpg"),
            Extension = ".jpg",
            SizeInBytes = 100
        };

        try
        {
            var result = await new ImageFileStorageService()
                .SaveCompressedImageAsync(stream, image, outPath);

            Assert.True(result.Success);
            Assert.Null(result.ErrorMessage);
            Assert.Equal(image, result.Original);
            Assert.NotNull(result.Compressed);
            Assert.Equal(outPath, result.Compressed.Path);
            Assert.Equal("compressed", result.Compressed.Name);
            Assert.Equal((ulong)bytes.Length, result.Compressed.SizeInBytes);
            Assert.Equal(bytes, await File.ReadAllBytesAsync(outPath));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task SaveCompressedImageAsync_ThrowsForBlankOutputPath()
    {
        var stream = new InMemoryRandomAccessStream();
        var image = new ImageData
        {
            Name = "original.jpg",
            Path = "original.jpg",
            Extension = ".jpg"
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => new ImageFileStorageService()
                .SaveCompressedImageAsync(stream, image, " "));
    }

    [Fact]
    public async Task SaveCompressedImageAsync_DoesNotOverwriteExistingFile()
    {
        var directory = CreateTempDirectory();
        var outPath = Path.Combine(directory, "compressed.jpg");
        var existingBytes = new byte[] { 99, 98, 97 };
        await File.WriteAllBytesAsync(outPath, existingBytes);

        var stream = new InMemoryRandomAccessStream();
        var writer = stream.AsStreamForWrite();
        await writer.WriteAsync(new byte[] { 10, 20, 30 });
        await writer.FlushAsync();
        var image = new ImageData
        {
            Name = "original.jpg",
            Path = Path.Combine(directory, "original.jpg"),
            Extension = ".jpg"
        };

        try
        {
            await Assert.ThrowsAsync<IOException>(
                () => new ImageFileStorageService()
                    .SaveCompressedImageAsync(stream, image, outPath));

            Assert.Equal(existingBytes, await File.ReadAllBytesAsync(outPath));
            Assert.Equal(new[] { outPath }, Directory.GetFiles(directory));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task SaveCompressedImageAsync_RejectsOutputPathWithInvalidCharacters()
    {
        var directory = CreateTempDirectory();
        var outPath = Path.Combine(directory, "invalid<name>.jpg");
        var stream = new InMemoryRandomAccessStream();
        var writer = stream.AsStreamForWrite();
        await writer.WriteAsync(new byte[] { 10, 20, 30 });
        await writer.FlushAsync();
        var image = new ImageData
        {
            Name = "original.jpg",
            Path = Path.Combine(directory, "original.jpg"),
            Extension = ".jpg"
        };

        try
        {
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => new ImageFileStorageService()
                    .SaveCompressedImageAsync(stream, image, outPath));

            Assert.Contains("invalid characters", exception.Message);
            Assert.Empty(Directory.GetFiles(directory));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void GetImage_ThrowsForBlankPath()
    {
        Assert.Throws<ArgumentException>(
            () => new ImageFileStorageService().GetImage(" "));
    }

    private static string CreateTempDirectory()
    {
        var directory = Path.Combine(
            Path.GetTempPath(),
            $"{nameof(ImageFileStorageServiceTests)}-{Guid.NewGuid():N}");

        Directory.CreateDirectory(directory);
        return directory;
    }
}
