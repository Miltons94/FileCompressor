using FileCompress.Core.Models;
namespace FileCompress.Core.Models;

public class CompressionResult
{
    public ImageData Original { get; set; } = null!;

    public ImageData? Compressed { get; set; }

    public bool Success { get; set; }

    public string? ErrorMessage { get; set; }
}