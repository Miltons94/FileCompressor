
using FileCompress.Core.Enums;
using FileCompress.Core.Models;

namespace FileCompress.Core.Repository;

public class ImageRepository
{
    public ImageData? GetImageData(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path, nameof(path));
        var extensions = new[] { ".jpg", ".png", ".jpeg" };

        var file = new FileInfo(path);

        if(!file.Exists)
            throw new FileNotFoundException("File does not exist!");

        var extension = file.Extension.ToLowerInvariant();
        if (!extensions.Contains(extension))
            throw new InvalidOperationException("Unsupported file format provided!");

        var imageType = extension switch
        {
            ".jpg" => ImageType.JPG,
            ".jpeg" => ImageType.JPEG,
            ".png" => ImageType.PNG,
            _ => throw new NotSupportedException(
                "Unsupported image file provided!"
            )
        };
        var imageFile = new ImageData
        {
            Name = file.Name,
            Path = file.FullName,
            Directory = file.DirectoryName!,
            ImageType = imageType,
            Bytes = file.Length,
            Extention = file.Extension
        };
        return imageFile;
    }
}