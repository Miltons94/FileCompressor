
using System.Drawing;
using FileCompress.Core.Models;
using FileCompress.Core.Services;

namespace FileCompressCLI;

class Program
{
    static void Main(string[] args)
    {
        var imageStorageService = new ImageFileStorageService();
        var imageCompressionService = new ImageFileCompressionService();
        Console.WriteLine("Enter the image path for your image: ");
        string? imagePath = Console.ReadLine();
        if (string.IsNullOrEmpty(imagePath))
        {
            Console.WriteLine("Please provide an image path!");
            return;
        }


        var imageData = imageStorageService.GetImage(imagePath);
        if (imageData != null)
        {
            Console.WriteLine(imageData.ToString());
            Console.WriteLine("Enter the output path: (optional)");
            string? outPath = Console.ReadLine();
            
            var result = imageCompressionService.CompressImageAsync(imageData).GetAwaiter().GetResult();
            PrintCompressionSummary(result);
        }
        
    }
    static void PrintCompressionSummary(
        CompressionResult result
    )
    {
        if (result is null)
            return;

        if (result.Success && result.Compressed != null)
        {
            var percent = (result.Compressed.SizeInBytes / result.Original.SizeInBytes) * 100;
            Print($"Original image snapshot: {result.Original.ToString()}");
            Print($"Final compressed image snapshot: {result.Compressed.ToString()}");
            Print($"Your image reduced in size by {percent}%");
        }
        

    }
    static void Print(object data)
    {
        Console.WriteLine($"{data}");
    }
}
