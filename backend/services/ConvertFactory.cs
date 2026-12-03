using backend.Models;

namespace backend.Services;

public class ConversionFactory
{
    private readonly IEnumerable<IFileConverter> _converters;

    public ConversionFactory(IEnumerable<IFileConverter> converters)
    {
        _converters = converters;
    }

    public async Task<ConversionResult> ConvertAsync(
        Stream inputStream,
        string originalFileName,
        string targetFormat
    )
    {
        // Determine input and output formats.
        string inputFormat = Path.GetExtension(originalFileName)
            .TrimStart('.')
            .ToLowerInvariant();

        string outputFormat = targetFormat.Trim().ToLowerInvariant();

        // Find a converter that supports this combination.
        IFileConverter converter = _converters.FirstOrDefault(
            c => c.CanConvert(inputFormat, outputFormat)
        ) ?? throw new ArgumentException(
            $"Unsupported conversion: {inputFormat} to {outputFormat}"
        );

        // Delegate the actual conversion.
        byte[] convertedBytes = await converter.ConvertAsync(
            inputStream,
            originalFileName,
            outputFormat
        );

        // Determine the output filename.
        string extension = outputFormat == "jpeg"
            ? "jpg"
            : outputFormat;

        string downloadName =
            Path.GetFileNameWithoutExtension(originalFileName)
            + "." + extension;

        // Determine the output MIME type.
        string contentType = outputFormat switch
        {
            "png" => "image/png",
            "jpg" or "jpeg" => "image/jpeg",
            "webp" => "image/webp",
            "pdf" => "application/pdf",
            "docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "txt" => "text/plain",
            _ => "application/octet-stream"
        };

        return new ConversionResult(
            convertedBytes,
            contentType,
            downloadName
        );
    }
}