
using FileCompress.Core.Models;
using FileCompress.Core.Enums;
namespace FileCompress.Core.Services;
public class ImageFileService
{
    public ImageData GetImage(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            throw new ArgumentNullException(nameof(path), "File path cannot be null");
        }

        var extentions =   new [] { ".jpg", ".png", ".jpeg" };
        if (!File.Exists(path))
        {
            throw new InvalidOperationException("The provided path is invalid!");
        }
    
        var file = new FileInfo(path);
        if (extentions.Contains(file.Extension))
        {
            throw new InvalidOperationException("Invalid image format provided!");
        }

        var imageFile = new ImageData
        {
            Name = file.Name,
            Path = file.FullName,
            Bytes = file.Length,
            Extention = file.Extension
        };
        return imageFile;
    }
}