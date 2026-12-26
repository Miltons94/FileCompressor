
using FileCompress.Core.Models;
using FileCompress.Core.Services;

namespace FileCompressCLI;

class Program
{
    public static ImageStorageService storageService { get; } = new();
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

        var imageData = storageService.GetImage(imagePath);
        Console.WriteLine(imageData.ToString());

        string outPath = Console.ReadLine();

        imageCompressionService.CompressImage(imageData, outPath, 75);
    }
}
