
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
    
        var file = new FileInfo(path);

        if (file == null)
        {
            throw new InvalidOperationException("Image file not found!");
        }
        
        if (!extentions.Contains(file.Extension))
        {
            throw new InvalidOperationException("Invalid image format provided!");
        }

        var imageFile = new ImageData
        {
            Name = file.Name,
            Path = file.FullName,
            Directory = file.Directory!.Name,
            Bytes = file.Length,
            Extention = file.Extension
        };
        return imageFile;
    }
}