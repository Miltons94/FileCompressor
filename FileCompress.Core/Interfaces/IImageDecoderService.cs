
using Windows.Graphics.Imaging;

namespace FileCompress.Core.Interfaces;
public interface IImageDecoderService
{
    Task<SoftwareBitmap> DecodeAsync(
        string inputPath
    );
}