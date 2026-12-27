using FileCompress.Core.Enums;
using FileCompress.Core.Services;

namespace FileCompressCLI;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        var error = string.Empty;
        if (args.Length == 0 ||
            !TryParseOptions(
                args,
                out var inputPath,
                out var outputPath,
                out var outputFormat,
                out var quality,
                out error))
        {
            if (args.Length > 0)
            {
                Console.Error.WriteLine(error);
            }

            PrintUsage();
            return 2;
        }

        var imageStorageService = new ImageFileStorageService();
        var imageData = imageStorageService.GetImage(inputPath);
        if (imageData is null)
        {
            Console.Error.WriteLine("The input image could not be read.");
            return 2;
        }

        var effectiveFormat = outputFormat ?? imageData.ImageType;
        if (outputPath is not null &&
            !HasMatchingExtension(outputPath, effectiveFormat))
        {
            Console.Error.WriteLine(
                "The output path extension must match the output format.");
            return 2;
        }

        var result = await new ImageFileCompressionService()
            .CompressImageAsync(
                imageData,
                quality,
                outputFormat,
                outputPath);

        if (!result.Success || result.Compressed is null)
        {
            Console.Error.WriteLine(
                result.ErrorMessage ?? "Image compression failed.");
            return 1;
        }

        var change = imageData.SizeInBytes == 0
            ? 0
            : ((double)imageData.SizeInBytes - result.Compressed.SizeInBytes) /
              imageData.SizeInBytes * 100;
        Console.WriteLine($"Output: {result.Compressed.Path}");
        Console.WriteLine(
            change >= 0
                ? $"Reduced by {change:0.00}%"
                : $"Increased by {Math.Abs(change):0.00}%");
        return 0;
    }

    private static bool TryParseOptions(
        string[] args,
        out string inputPath,
        out string? outputPath,
        out ImageType? outputFormat,
        out ulong quality,
        out string error)
    {
        inputPath = args[0];
        outputPath = null;
        outputFormat = null;
        quality = 75;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(inputPath))
        {
            error = "An input path is required.";
            return false;
        }

        for (var index = 1; index < args.Length; index += 2)
        {
            if (index + 1 >= args.Length)
            {
                error = $"Missing value for option '{args[index]}'.";
                return false;
            }

            var value = args[index + 1];
            switch (args[index])
            {
                case "--output":
                    outputPath = value;
                    break;
                case "--format":
                    if (!TryParseImageType(value, out var parsedFormat))
                    {
                        error = $"Unsupported output format '{value}'.";
                        return false;
                    }

                    outputFormat = parsedFormat;
                    break;
                case "--quality":
                    if (!ulong.TryParse(value, out quality) ||
                        quality is < 1 or > 100)
                    {
                        error = "Quality must be a number between 1 and 100.";
                        return false;
                    }

                    break;
                default:
                    error = $"Unknown option '{args[index]}'.";
                    return false;
            }
        }

        if (outputPath is not null && string.IsNullOrWhiteSpace(outputPath))
        {
            error = "The output path cannot be blank.";
            return false;
        }

        return true;
    }

    private static bool TryParseImageType(string value, out ImageType imageType)
    {
        switch (value.ToLowerInvariant())
        {
            case "jpg":
            case "jpeg":
                imageType = ImageType.JPEG;
                return true;
            case "png":
                imageType = ImageType.PNG;
                return true;
            case "bmp":
                imageType = ImageType.BMP;
                return true;
            case "gif":
                imageType = ImageType.GIF;
                return true;
            case "tif":
            case "tiff":
                imageType = ImageType.TIFF;
                return true;
            default:
                imageType = default;
                return false;
        }
    }

    private static bool HasMatchingExtension(string path, ImageType imageType)
    {
        var extension = Path.GetExtension(path);
        return imageType switch
        {
            ImageType.JPG or ImageType.JPEG =>
                extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
                extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase),
            ImageType.PNG => extension.Equals(".png", StringComparison.OrdinalIgnoreCase),
            ImageType.BMP => extension.Equals(".bmp", StringComparison.OrdinalIgnoreCase),
            ImageType.GIF => extension.Equals(".gif", StringComparison.OrdinalIgnoreCase),
            ImageType.TIFF =>
                extension.Equals(".tif", StringComparison.OrdinalIgnoreCase) ||
                extension.Equals(".tiff", StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }

    private static void PrintUsage() =>
        Console.Error.WriteLine(
            "Usage: FileCompressCLI <input-path> [--output <path>] " +
            "[--format <jpg|png|bmp|gif|tiff>] [--quality 1-100]");
}
