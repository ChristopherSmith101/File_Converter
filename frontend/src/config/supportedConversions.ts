const supportedConversions: Record<string, string[]> = {
	"png": ["jpg", "webp", "pdf"],
	"jpg": ["png", "webp", "pdf"],
	"jpeg": ["png", "webp", "pdf"],
	"webp": ["png", "jpg", "pdf"],

	"docx": ["pdf"],
	"txt": ["pdf"]
};

export { supportedConversions };