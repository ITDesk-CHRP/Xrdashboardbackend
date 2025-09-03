
using Vrms.Common.Models.Common;

namespace Vrms.Licence.Domain.Models.Request;


public class TableFileRequest : TableRequest
{
}


public class TableFileResponse
{
    public string? OrganizationId { get; set; }
    public string? OrganizationName { get; set; }
    public int? NoOffEmployee { get; set; }
    public string? PrimaryMobileNo { get; set; }
    public string? PrimaryEmail { get; set; }
    public string? BusinessTypeName { get; set; }
    public DateTime? LastActivityDateTime { get; set; }
    public int? NoOffActiveDevice { get; set; } = 0;
    public int? NoOffModule { get; set; } = 0;
    public string? LocationName { get; set; }
    public int? NoOffTeamLeader { get; set; } = 0;
}
public class AppFileRequest : TableRequest
{
    public string? OrganizationId { get; set; }
}

public class AppFileResponse
{
    
    public string? FileId { get; set; }
    public string? FileName { get; set; }
    public string? ApkFileUrl { get; set; }
    public string? ApkDeviceOutputFile { get; set; }
    public string? ExeFileUrl { get; set; }
    public string? ExeDeviceOutputFile { get; set; }
    public string? PackageName { get; set; }
    public string? ExeName { get; set; }
}

public class EditFileRequest 
{
    public required string FileGuid { get; set; }
}
public class EditFileResponse
{
    public string? FileName { get; set; }
    public string? FileGuid { get; set; }
    public string? FileStatus { get; set; }
    public string? FileId { get; set; }
    public string? FileSize { get; set; }
    public string? FileType { get; set; }
    public string? ApkFileUrl { get; set; }
    public string? ApkDeviceOutputFile{get;set;}
    public string? PackageName { get; set; }
    public string? ExeFileUrl { get; set; }
    public string? ExeDeviceOutputFile { get; set; }
    public string? ExeName { get; set; }
}


