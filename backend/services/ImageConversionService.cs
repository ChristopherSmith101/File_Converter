using ImageMagick;

namespace backend.Services;

public class ImageConversionService : IFileConverter
{
    public bool CanConvert(string inputFormat, string outputFormat)
    {
        string[] imageFormats = ["png", "jpg", "jpeg", "webp"];

        return imageFormats.Contains(inputFormat)
            && imageFormats.Contains(outputFormat);
    }
    public async Task<byte[]> ConvertAsync(
        Stream inputStream,
        string originalFileName,
        string targetFormat)
    {
        using var image = new MagickImage(inputStream);

        switch (targetFormat.ToLowerInvariant())
        {
            case "png":
                image.Format = MagickFormat.Png;
                break;

            case "jpg":
            case "jpeg":
                image.Format = MagickFormat.Jpeg;
                break;

            case "webp":
                image.Format = MagickFormat.WebP;
                break;

            default:
                throw new ArgumentException(
                    $"Unsupported target format: {targetFormat}"
                );
        }

        using var outputStream = new MemoryStream();

        await image.WriteAsync(outputStream);

        return outputStream.ToArray();
    }
}