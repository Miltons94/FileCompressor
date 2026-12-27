using FileCompress.Core.Enums;
namespace FileCompress.Core.Models;
public class ImageData
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string Extention { get; set; } = string.Empty;
    public ImageType ImageType { get; set; }
    public ulong SizeInBytes { get; set; }

    public override string ToString()
    {
        return $"Image name: {this.Name}\n Image size: {this.SizeInBytes}\n Image extention: {this.Extention}";
    }

}                                                           