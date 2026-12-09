using ImageMagick;

namespace AdopcionDbAPI.Services;

public sealed class ImageConversionException(string message, Exception innerException)
    : Exception(message, innerException);

public static class ImageWebpConverter
{
    public const string ContentType = "image/webp";
    private const int Quality = 85;

    public static byte[] Convert(Stream source)
    {
        try
        {
            using var image = new MagickImage(source);
            image.Format = MagickFormat.WebP;
            image.Quality = Quality;
            return image.ToByteArray();
        }
        catch (MagickException exception)
        {
            throw new ImageConversionException("The uploaded file is not a valid image.", exception);
        }
    }

    public static byte[] Convert(byte[] source)
    {
        using var stream = new MemoryStream(source, writable: false);
        return Convert(stream);
    }
}
