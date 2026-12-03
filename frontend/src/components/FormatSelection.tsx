type FormatSelectionProps = {
    formats: string[];
    selectedFormat: string;
    onFormatChange: (format: string) => void;
};

function FormatSelection({
    formats,
    selectedFormat,
    onFormatChange
}: FormatSelectionProps) {
    return (
        <div className="format-selection">
            <label htmlFor="target-format">Convert to: </label>

            <select
                id="target-format"
                value={selectedFormat}
                onChange={(e) => onFormatChange(e.target.value)}
                required
            >
                <option value="">Select a format</option>

                {formats.map((format) => (
                    <option key={format} value={format}>
                        {format.toUpperCase()}
                    </option>
                ))}
            </select>
        </div>
    );
}

export default FormatSelection;