using System.Diagnostics;

namespace backend.Services;

public class DocumentConversionService : IFileConverter
{
    private readonly string libreOfficePath =
        "soffice"; // Assumes LibreOffice is in the system PATH.

    public bool CanConvert(string inputFormat, string outputFormat)
    {
        string[] documentFormats = ["docx", "txt"];

        bool isDocument = documentFormats.Contains(inputFormat);

        bool isSupportedImage =
            inputFormat is "png" or "jpg" or "jpeg" or "webp";

        return outputFormat == "pdf"
            && (isDocument || isSupportedImage);
    }

    public async Task<byte[]> ConvertAsync(
        Stream inputStream,
        string originalFileName,
        string targetFormat)
    {
        // Create a unique temporary directory for this conversion.
        string tempDirectory = Path.Combine(
            Path.GetTempPath(),
            "FileConverter",
            Guid.NewGuid().ToString()
        );

        Directory.CreateDirectory(tempDirectory);

        try
        {
            // Save the uploaded document to the temporary directory.
            string inputPath = Path.Combine(
                tempDirectory,
                "input" + Path.GetExtension(originalFileName).ToLowerInvariant()
            );

            await using (FileStream fileStream = File.Create(inputPath))
            {
                await inputStream.CopyToAsync(fileStream);
            }

            // Configure the LibreOffice process.
            var processInfo = new ProcessStartInfo
            {
                FileName = libreOfficePath,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            // Convert the document without opening the LibreOffice GUI.
            processInfo.ArgumentList.Add("--headless");
            processInfo.ArgumentList.Add("--convert-to");
            processInfo.ArgumentList.Add(targetFormat);
            processInfo.ArgumentList.Add("--outdir");
            processInfo.ArgumentList.Add(tempDirectory);
            processInfo.ArgumentList.Add(inputPath);

            using var process = new Process
            {
                StartInfo = processInfo
            };

            process.Start();

            // Read process output while LibreOffice runs.
            Task<string> outputTask =
                process.StandardOutput.ReadToEndAsync();

            Task<string> errorTask =
                process.StandardError.ReadToEndAsync();

            // Stop waiting if the conversion takes too long.
            using var timeout = new CancellationTokenSource(
                TimeSpan.FromSeconds(30)
            );

            try
            {
                await process.WaitForExitAsync(timeout.Token);
            }
            catch (OperationCanceledException)
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                }

                await process.WaitForExitAsync();

                throw new TimeoutException(
                    "Document conversion exceeded the time limit."
                );
            }

            string output = await outputTask;
            string error = await errorTask;

            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    $"LibreOffice conversion failed: {error}"
                );
            }

            // Locate the converted document.
            string outputPath = Path.Combine(
                tempDirectory,
                "input." + targetFormat.ToLowerInvariant()
            );

            if (!File.Exists(outputPath))
            {
                throw new InvalidOperationException(
                    $"Converted file was not created. {output} {error}"
                );
            }

            // Return the converted document as binary data.
            return await File.ReadAllBytesAsync(outputPath);
        }
        finally
        {
            // Delete the temporary input and output files.
            if (Directory.Exists(tempDirectory))
            {
                Directory.Delete(tempDirectory, recursive: true);
            }
        }
    }
}