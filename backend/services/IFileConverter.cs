namespace backend.Services;

public interface IFileConverter
{
    bool CanConvert(string inputFormat, string outputFormat);

    Task<byte[]> ConvertAsync(
        Stream inputStream,
        string originalFileName,
        string targetFormat
    );
}