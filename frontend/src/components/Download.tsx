import { useEffect, useState } from "react";

type DownloadProps = {
    file: Blob;
    fileName: string;
};

function Download({ file, fileName }: DownloadProps) {
    const [downloadUrl, setDownloadUrl] = useState<string | null>(null);

    useEffect(() => {
        const url = URL.createObjectURL(file);

        setDownloadUrl(url);

        return () => {
            URL.revokeObjectURL(url);
        };
    }, [file]);

    return (
        <div className="download-container">
            <a href={downloadUrl ?? undefined} download={fileName}>
                Download {fileName}
            </a>
        </div>
    );
}

export default Download;