namespace backend.Models;

public record ConversionResult(
    byte[] Data,
    string ContentType,
    string FileName
);