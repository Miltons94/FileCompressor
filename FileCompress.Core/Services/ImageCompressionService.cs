
using FileCompress.Core.Models;
using System.IO;
using System.Drawing.Imaging;
using System.Drawing;
using System.Reflection.Metadata.Ecma335;
using FileCompress.Core.Enums;
namespace FileCompress.Core.Services;

public class ImageFileCompressionService
{
    public void CompressImage(ImageData image, string destinationPath, int quality = 75)
    {
        try
        {
            var bmp = new Bitmap(image.Path);
            ImageCodecInfo imageCodecInfo = image.ImageType switch
            {
                ImageType.JPEG => GetCodecInfo(ImageFormat.Jpeg),
                ImageType.JPG => GetCodecInfo(ImageFormat.Jpeg),
                ImageType.PNG => GetCodecInfo(ImageFormat.Png),
                _ => null
            };

            if (imageCodecInfo == null)
            {
                throw new Exception("Invalid image codec info!");
            }

            var encoderParameters = new EncoderParameters(1);
            encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, quality);

            if (!destinationPath.EndsWith(".jpg") || !destinationPath.EndsWith(".jpeg") || !destinationPath.EndsWith(".png"))
            {
                destinationPath = $"{image.Name}-compressed.{image.Extention}";
            }
            bmp.Save(destinationPath, imageCodecInfo, encoderParameters);
            
            Console.WriteLine($"Old file size: {image.Bytes}, New file size: {bmp.Size}");

        } catch(Exception ex)
        {
            throw new Exception($"An error occured, {ex.Message}");
        }
    }
    static ImageCodecInfo? GetCodecInfo(ImageFormat format)
    {
        ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();
        foreach(var codec in codecs)
        {
            if (codec.FormatID == format.Guid)
                return codec;
        }
        return null;
    }
}