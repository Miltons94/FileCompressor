
using FileCompress.Core.Models;
using FileCompress.Core.Services;

namespace FileCompressCLI;

class Program
{
    public static ImageFileService imageFileService { get; } = new();
    public static ImageFileCompressionService imageCompressionService { get; } = new();
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the image path for your image: ");
        string? imagePath = Console.ReadLine();
        if (string.IsNullOrEmpty(imagePath))
        {
            Console.WriteLine("Please provide an image path!");
            return;
        }

        var imageData = imageFileService.GetImage(imagePath);
        Console.WriteLine(imageData.ToString());

        imageCompressionService.CompressImage(imageData, imageData.Directory, 75);
    }
}
