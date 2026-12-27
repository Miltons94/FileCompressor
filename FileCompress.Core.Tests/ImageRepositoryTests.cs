using FileCompress.Core.Enums;
using FileCompress.Core.Repository;

namespace FileCompress.Core.Tests;

public class ImageRepositoryTests
{
    [Theory]
    [InlineData(".jpg", ImageType.JPEG)]
    [InlineData(".jpeg", ImageType.JPEG)]
    [InlineData(".png", ImageType.PNG)]
    public void GetImageData_ReturnsImageMetadata_ForSupportedFiles(
        string extension,
        ImageType expectedType)
    {
        var directory = CreateTempDirectory();
        var path = Path.Combine(directory, $"image{extension}");

        try
        {
            File.WriteAllBytes(path, [1, 2, 3, 4]);

            var result = new ImageRepository().GetImageData(path);

            Assert.NotNull(result);
            Assert.Equal($"image{extension}", result.Name);
            Assert.Equal(Path.GetFullPath(path), result.Path);
            Assert.Equal(extension, result.Extension);
            Assert.Equal(expectedType, result.ImageType);
            Assert.Equal(4UL, result.SizeInBytes);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void GetImageData_ThrowsForMissingFile()
    {
        var repository = new ImageRepository();
        var missingPath = Path.Combine(CreateTempDirectory(), "missing.jpg");

        Assert.Throws<FileNotFoundException>(
            () => repository.GetImageData(missingPath));
    }

    [Fact]
    public void GetImageData_ThrowsForUnsupportedExtension()
    {
        var directory = CreateTempDirectory();
        var path = Path.Combine(directory, "image.gif");

        try
        {
            File.WriteAllBytes(path, [1, 2, 3]);

            Assert.Throws<InvalidOperationException>(
                () => new ImageRepository().GetImageData(path));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void GetImageData_ThrowsForBlankPath(string path)
    {
        Assert.Throws<ArgumentException>(
            () => new ImageRepository().GetImageData(path));
    }

    private static string CreateTempDirectory()
    {
        var directory = Path.Combine(
            Path.GetTempPath(),
            $"{nameof(ImageRepositoryTests)}-{Guid.NewGuid():N}");

        Directory.CreateDirectory(directory);
        return directory;
    }
}
