type UploadProps = {
    onFileSelected: (file: File | null) => void;
};

function Upload({ onFileSelected }: UploadProps) {

    const handleFileChange = (
        e: React.ChangeEvent<HTMLInputElement>
    ) => {
        const selectedFile = e.target.files?.[0] ?? null;

        onFileSelected(selectedFile);
    };

    return (
        <div className="upload-container">
            <input
                type="file"
                name="file"
                required
                onChange={handleFileChange}
            />
        </div>
    );
}

export default Upload;