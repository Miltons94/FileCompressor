
using FileCompress.Core.Models;

namespace FileCompress.Core.Interfaces;

public interface IImageCompressionService
{
    Task<CompressionResult> CompressImageAsync(
        ImageData imageData,
        ulong quality = 75
    );
}