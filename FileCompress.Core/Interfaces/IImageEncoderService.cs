
using FileCompress.Core.Enums;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace FileCompress.Core.Interfaces;

public interface IImageEncoderService
{
    Task<IRandomAccessStream> EncodeAsync(
        SoftwareBitmap bitmap,
        ImageType imageType,
        ulong quality
    );
}