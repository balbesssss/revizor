using System;
using Revizor_Service.Application.Response;

namespace Revizor_Service.Application.Interface;

public interface IPlanExportService
{
    ExportedFile ExportAssigments(DataCurrentPlanOfAssigment data, string format);
}
