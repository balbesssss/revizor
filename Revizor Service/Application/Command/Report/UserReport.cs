namespace Revizor_Service.Application.Command.Report;

public record UserReport (Guid Id, string FullNameForFile, string? FullName = null);
