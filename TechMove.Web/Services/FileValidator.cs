namespace TechMove.Web.Services;

/// <summary>
/// Thrown when an uploaded file fails validation (e.g. wrong file type).
/// </summary>
public class InvalidFileTypeException : Exception
{
    public InvalidFileTypeException(string message) : base(message)
    {
    }
}

/// <summary>
/// Validates uploaded "Signed Agreement" files. Only PDF is allowed.
/// Pure logic (operates on file name/content-type strings) so it can be unit
/// tested without needing a real IFormFile / HTTP request.
/// </summary>
public static class FileValidator
{
    private const string AllowedExtension = ".pdf";
    private const string AllowedContentType = "application/pdf";

    /// <summary>
    /// Validates the file name (and optionally content type). Throws
    /// <see cref="InvalidFileTypeException"/> if the file is not a PDF.
    /// </summary>
    public static void ValidatePdf(string fileName, string? contentType = null)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new InvalidFileTypeException("No file was provided.");

        var extension = Path.GetExtension(fileName);

        if (!string.Equals(extension, AllowedExtension, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidFileTypeException(
                $"File type '{extension}' is not allowed. Only {AllowedExtension} files may be uploaded.");
        }

        if (contentType is not null &&
            !string.Equals(contentType, AllowedContentType, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidFileTypeException(
                $"Content type '{contentType}' is not allowed. Only {AllowedContentType} is accepted.");
        }
    }
}
