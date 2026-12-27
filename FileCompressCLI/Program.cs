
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

            Console.WriteLine("Enter your quality of choice: ");
            bool _ = ulong.TryParse(Console.ReadLine(), out ulong quality);

            var result = imageCompressionService.CompressImageAsync(imageData, quality: quality).GetAwaiter().GetResult();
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
            var diff = result.Original.SizeInBytes - result.Compressed.SizeInBytes;
            var percent = (float)diff / (float)result.Original.SizeInBytes * 100.0;
            Print($"Original image snapshot: {result.Original.ToString()}");
            Print($"Final compressed image snapshot: {result.Compressed.ToString()}");
            Print($"Your image reduced in size by {percent.ToString("0.00")}%");
        } 
        else if (result.ErrorMessage is not null)
        {
            Print(result.ErrorMessage);
        }
    }
    static void Print(object data)
    {
        Console.WriteLine($"{data}");
    }
}
