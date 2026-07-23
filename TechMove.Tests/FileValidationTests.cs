using TechMove.Web.Services;
using Xunit;

namespace TechMove.Tests;

public class FileValidationTests
{
    [Fact]
    public void ValidatePdf_ExeFile_ThrowsInvalidFileTypeException()
    {
        var ex = Assert.Throws<InvalidFileTypeException>(
            () => FileValidator.ValidatePdf("virus.exe", "application/octet-stream"));

        Assert.Contains(".exe", ex.Message);
    }

    [Theory]
    [InlineData("agreement.docx")]
    [InlineData("agreement.jpg")]
    [InlineData("agreement.txt")]
    [InlineData("agreement")]          // no extension at all
    public void ValidatePdf_NonPdfExtensions_ThrowsInvalidFileTypeException(string fileName)
    {
        Assert.Throws<InvalidFileTypeException>(() => FileValidator.ValidatePdf(fileName));
    }

    [Fact]
    public void ValidatePdf_ValidPdfFile_DoesNotThrow()
    {
        var exception = Record.Exception(() => FileValidator.ValidatePdf("signed-agreement.pdf", "application/pdf"));

        Assert.Null(exception);
    }

    [Fact]
    public void ValidatePdf_PdfExtensionButWrongContentType_ThrowsInvalidFileTypeException()
    {
        Assert.Throws<InvalidFileTypeException>(
            () => FileValidator.ValidatePdf("agreement.pdf", "application/zip"));
    }

    [Fact]
    public void ValidatePdf_CaseInsensitiveExtension_DoesNotThrow()
    {
        var exception = Record.Exception(() => FileValidator.ValidatePdf("AGREEMENT.PDF"));

        Assert.Null(exception);
    }

    [Fact]
    public void ValidatePdf_EmptyFileName_ThrowsInvalidFileTypeException()
    {
        Assert.Throws<InvalidFileTypeException>(() => FileValidator.ValidatePdf(""));
    }
}
