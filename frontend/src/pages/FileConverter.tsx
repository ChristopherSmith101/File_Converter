import { useState } from "react";
import Upload from "../components/Upload";
import FormatSelection from "../components/FormatSelection";
import Download from "../components/Download";
import { supportedConversions } from "../config/supportedConversions";

function FileConverter() {
    const [file, setFile] = useState<File | null>(null);
    const [targetFormat, setTargetFormat] = useState("");
    const [convertedFile, setConvertedFile] = useState<Blob | null>(null);
    const [downloadName, setDownloadName] = useState("");
    const [isConverting, setIsConverting] = useState(false);
    const [error, setError] = useState("");

    // Determine which output formats are available.
	const getAvailableFormats = (file: File): string[] => {
		const extension = file.name
			.split(".")
			.pop()
			?.toLowerCase();

		if (!extension) {
			return [];
		}

		return supportedConversions[extension] ?? [];
	};

    const availableFormats = file ? getAvailableFormats(file) : [];

    // Handle file selection.
    const handleFileSelected = (selectedFile: File | null) => {
        setFile(selectedFile);
        setTargetFormat("");
        setConvertedFile(null);
        setDownloadName("");
        setError("");
    };

    // Handle output format selection.
    const handleFormatChange = (format: string) => {
        setTargetFormat(format);
        setConvertedFile(null);
        setDownloadName("");
        setError("");
    };

    // Send the file to the C# backend for conversion.
    const handleConvert = async () => {
        if (!file || !targetFormat || isConverting) return;

        setIsConverting(true);
        setConvertedFile(null);
        setDownloadName("");
        setError("");

        const formData = new FormData();
        formData.append("file", file);
        formData.append("targetFormat", targetFormat);

        try {
            const response = await fetch(
                "http://localhost:5038/api/convert",
                {
                    method: "POST",
                    body: formData
                }
            );

            if (!response.ok) {
                throw new Error(`Conversion failed: HTTP ${response.status}`);
            }

            // The backend returns binary file data, not JSON.
            const result = await response.blob();

            setConvertedFile(result);

            // Construct the filename for downloading.
            const lastDot = file.name.lastIndexOf(".");
            const originalName =
                lastDot > 0 ? file.name.substring(0, lastDot) : file.name;

            setDownloadName(`${originalName}.${targetFormat}`);

        } catch (err) {
            setError(
                err instanceof Error
                    ? err.message
                    : "An unexpected error occurred."
            );
        } finally {
            setIsConverting(false);
        }
    };

    return (
        <div className="file-converter">
            <h1>File Converter</h1>
            <p>Please select a file to convert.</p>

            <Upload onFileSelected={handleFileSelected} />

            {file && (
                <div className="conversion-options">
                    <p>Selected file: {file.name}</p>

                    {availableFormats.length > 0 ? (
                        <>
                            <FormatSelection
                                formats={availableFormats}
                                selectedFormat={targetFormat}
                                onFormatChange={handleFormatChange}
                            />

                            <button
                                type="button"
                                disabled={!targetFormat || isConverting}
                                onClick={handleConvert}
                            >
                                {isConverting ? "Converting..." : "Convert"}
                            </button>
                        </>
                    ) : (
                        <p>This file type is not currently supported.</p>
                    )}
                </div>
            )}

            {error && (
                <p className="conversion-error" role="alert">
                    {error}
                </p>
            )}

            {convertedFile && (
                <Download
                    file={convertedFile}
                    fileName={downloadName}
                />
            )}
        </div>
    );
}

export default FileConverter;