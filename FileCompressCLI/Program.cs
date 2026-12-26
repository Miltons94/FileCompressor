
using FileCompress.Core.Models;
using FileCompress.Core.Services;

namespace FileCompressCLI;

public class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Enter the image path for your image: ");
        string? imagePath = Console.ReadLine();
        if (string.IsNullOrEmpty(imagePath))
        {
            Console.WriteLine("Please provide an image path!");
            return;
        }

        var imageData = new ImageFileService().GetImage(imagePath);
        Console.WriteLine(imageData.ToString());

    }
}
