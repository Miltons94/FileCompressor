using FileCompress.Core.Models;
using FileCompress.Core.Services;

namespace FileCompress.Core.Tests;

public class ImageFileCompressionServiceTests
{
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
}
