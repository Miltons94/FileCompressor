
namespace FileCompress.Core.Models;
public class ImageData
{
    public string Name { get; set; } = $"image-{DateTime.Now.ToString()}";
    public string Path { get; set; } = string.Empty;
    public string Extention { get; set; } = string.Empty;
    public long Bytes { get; set; }

    public override string ToString()
    {
        return $"Image name: {this.Name}\n Image size: {this.Bytes}\n Image extention: {this.Extention}";
    }

}                                                           