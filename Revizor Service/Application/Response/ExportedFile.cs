namespace Revizor_Service.Application.Response;

public record ExportedFile
(
    byte[] Content,
    string ContentType,
    string FileName
);