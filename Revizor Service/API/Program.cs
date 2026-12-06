using Revizor_Service.API.Endoints;
using Revizor_Service.API.Extension;
using Revizor_Service.API.MiddleWare;

var builder = WebApplication.CreateBuilder(args);
builder.RegisterServices();

var app = builder.Build();

app.RegisterMiddleWare();
app.RoleBuilderEndoints();
app.UserBuiderEndpoints();
app.ServiceBuilderEndpoints();
app.FacilityBuilderEndpoints();
app.PlanBuilderEndpoint();
app.PlanAssigmentBuilderEndpoint();
app.RecordBuilderEndpoints();
app.ReportBuilderEndpoints();

app.Run();