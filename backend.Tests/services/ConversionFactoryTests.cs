using backend.Services;
using ImageMagick;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text;

namespace backend.Tests.Services;

public class ConversionFactoryTests
{
    [Fact]
    public async Task ConvertAsync_NoConvertersAvailable_ThrowsArgumentException()
    {
        // Arrange
        var converters = Array.Empty<IFileConverter>();
        var factory = new ConversionFactory(converters);
        using var stream = new MemoryStream();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            factory.ConvertAsync(stream, "image.png", "docx")
        );
    }
	[Fact]
	public async Task convertAsync_SuccessfulPngToJpegConversion_ReturnsExpectedResult()
	{
		// Arrange
		var documentConverter = new DocumentConversionService();
		var imageConverter = new ImageConversionService();
		var converters = new IFileConverter[] { documentConverter, imageConverter };
		var factory = new ConversionFactory(converters);

		using var image = new MagickImage(MagickColors.Red, 100, 100); // Create a simple red image
		image.Format = MagickFormat.Png;
		using var stream = new MemoryStream(image.ToByteArray());

		// Act
		var res = await factory.ConvertAsync(stream, "test_image.png", "jpeg");

		// Assert
		Assert.Equal("image/jpeg", res.ContentType);
		Assert.Equal("test_image.jpg", res.FileName);
		Assert.NotEmpty(res.Data);

		using var convertedImage = new MagickImage(res.Data);

		Assert.Equal(MagickFormat.Jpeg, convertedImage.Format);
		Assert.Equal(100u, convertedImage.Width);
		Assert.Equal(100u, convertedImage.Height);
	}
	[Fact]
	 public async Task convertAsync_SuccessfulDocxToPdfConversion_ReturnsExpectedResult()
	{
		// Arrange
		var documentConverter = new DocumentConversionService();
		var converters = new IFileConverter[] { documentConverter };
		var factory = new ConversionFactory(converters);

		// Create a simple DOCX file in memory
		using var docxStream = new MemoryStream();
		using (var wordDoc = WordprocessingDocument.Create(docxStream, WordprocessingDocumentType.Document, true))
		{
			var mainPart = wordDoc.AddMainDocumentPart();
			mainPart.Document = new Document();
			var body = mainPart.Document.AppendChild(new Body());
			var paragraph = body.AppendChild(new Paragraph());
			paragraph.AppendChild(new Run(new Text("Hello, World!")));
			mainPart.Document.Save();
		}
		docxStream.Position = 0; // Reset stream position to the beginning

		// Act
		var res = await factory.ConvertAsync(docxStream, "test_document.docx", "pdf");

		// Assert
		Assert.Equal("application/pdf", res.ContentType);
		Assert.Equal("test_document.pdf", res.FileName);
		Assert.NotEmpty(res.Data);

		Assert.True(res.Data.Length >= 5);

		Assert.Equal(
			"%PDF-",
			Encoding.ASCII.GetString(res.Data, 0, 5)
		);
	}
	[Fact]
	public async Task convertAsync_SuccessfulTxtToPdfConversion_ReturnsExpectedResult()
	{
		// Arrange
		var documentConverter = new DocumentConversionService();
		var converters = new IFileConverter[] { documentConverter };
		var factory = new ConversionFactory(converters);

		// Create a simple TXT file in memory
		using var txtStream = new MemoryStream(Encoding.UTF8.GetBytes("Hello, World!"));

		// Act
		var res = await factory.ConvertAsync(txtStream, "test_document.txt", "pdf");

		// Assert
		Assert.Equal("application/pdf", res.ContentType);
		Assert.Equal("test_document.pdf", res.FileName);
		Assert.NotEmpty(res.Data);
	}
	[Fact]
	public async Task ConvertAsync_UnsupportedFormatWithConverters_ThrowsArgumentException()
	{
		// Arrange
		var converters = new IFileConverter[]
		{
			new ImageConversionService(),
			new DocumentConversionService()
		};

		var factory = new ConversionFactory(converters);
		using var stream = new MemoryStream();

		// Act & Assert
		var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
			factory.ConvertAsync(stream, "test.png", "xyz")
		);

		Assert.Equal(
			"Unsupported conversion: png to xyz",
			exception.Message
		);
	}
	[Fact]
	public async Task ConvertAsync_UppercaseInputExtension_ReturnsExpectedResult()
	{
		// Arrange
		var converters = new IFileConverter[]
		{
			new ImageConversionService()
		};

		var factory = new ConversionFactory(converters);

		using var image = new MagickImage(MagickColors.Red, 100, 100);
		image.Format = MagickFormat.Png;
		using var stream = new MemoryStream(image.ToByteArray());

		// Act
		var res = await factory.ConvertAsync(stream, "test.PNG", "jpeg");

		// Assert
		Assert.Equal("test.jpg", res.FileName);
		Assert.Equal("image/jpeg", res.ContentType);

		using var convertedImage = new MagickImage(res.Data);
		Assert.Equal(MagickFormat.Jpeg, convertedImage.Format);
	}
	[Fact]
	public async Task ConvertAsync_UppercaseTargetFormat_ReturnsExpectedResult()
	{
		// Arrange
		var converters = new IFileConverter[]
		{
			new ImageConversionService()
		};

		var factory = new ConversionFactory(converters);

		using var image = new MagickImage(MagickColors.Red, 100, 100);
		image.Format = MagickFormat.Png;
		using var stream = new MemoryStream(image.ToByteArray());

		// Act
		var res = await factory.ConvertAsync(stream, "test.png", "JPEG");

		// Assert
		Assert.Equal("test.jpg", res.FileName);
		Assert.Equal("image/jpeg", res.ContentType);

		using var convertedImage = new MagickImage(res.Data);
		Assert.Equal(MagickFormat.Jpeg, convertedImage.Format);
	}
	[Fact]
	public async Task ConvertAsync_TargetFormatWithWhitespace_ReturnsExpectedResult()
	{
		// Arrange
		var converters = new IFileConverter[]
		{
			new ImageConversionService()
		};

		var factory = new ConversionFactory(converters);

		using var image = new MagickImage(MagickColors.Red, 100, 100);
		image.Format = MagickFormat.Png;
		using var stream = new MemoryStream(image.ToByteArray());

		// Act
		var res = await factory.ConvertAsync(stream, "test.png", "  jpeg  ");

		// Assert
		Assert.Equal("test.jpg", res.FileName);
		Assert.Equal("image/jpeg", res.ContentType);

		using var convertedImage = new MagickImage(res.Data);
		Assert.Equal(MagickFormat.Jpeg, convertedImage.Format);
	}
	[Fact]
	public async Task ConvertAsync_FileNameWithMultiplePeriods_PreservesFileName()
	{
		// Arrange
		var converters = new IFileConverter[]
		{
			new ImageConversionService()
		};

		var factory = new ConversionFactory(converters);

		using var image = new MagickImage(MagickColors.Red, 100, 100);
		image.Format = MagickFormat.Png;
		using var stream = new MemoryStream(image.ToByteArray());

		// Act
		var res = await factory.ConvertAsync(
			stream,
			"my.image.version.2.png",
			"jpeg"
		);

		// Assert
		Assert.Equal("my.image.version.2.jpg", res.FileName);
		Assert.Equal("image/jpeg", res.ContentType);
	}
}