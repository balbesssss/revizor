using System.Net.Http.Headers;
using System.Text.Json;
using NBomber.Contracts;  
using NBomber.CSharp;
using NBomber.Http.CSharp;

const string BaseUrl = "http://localhost:5196";
const string FirstName = "admin";
const string SecondName = "admin";
const string LastName = "admin";
string Password = "admin123";

using var httpClient = Http.CreateDefaultClient();
httpClient.BaseAddress = new Uri(BaseUrl);

var init = async (IScenarioInitContext context) =>
{
    var loginRequest = Http.CreateRequest("POST", "/service/login")
        .WithJsonBody(new
        {
            firstName = FirstName,
            secondName = SecondName,
            lastName = LastName, password=Password
        });

    var loginResponse = await httpClient.SendRequest(loginRequest);

    if (loginResponse.IsError)
    {
        throw new Exception($"Login failed: {loginResponse.StatusCode}");
    }

    var json = await loginResponse.Payload.Value.Content.ReadAsStringAsync();
    using var doc = JsonDocument.Parse(json);
    var accessToken = doc.RootElement.GetProperty("accessToken").GetString()
                      ?? throw new Exception("Не удалось получить accessToken");

    httpClient.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", accessToken);
};

var scenario = Scenario.Create("Revizor_Service_Load", async context =>
{
    var step1 = await Step.Run("GET /plan", context, async () =>
    {
        var request = Http.CreateRequest("GET", "/plan");
        var response = await httpClient.SendRequest(request);
        return response;   // Response<HttpResponseMessage> → IResponse
    });

    var step2 = await Step.Run("GET /plan-assigment", context, async () =>
    {
        var request = Http.CreateRequest("GET", "/plan-assigment");
        var response = await httpClient.SendRequest(request);
        return response;
    });

    var step3 = await Step.Run("POST /record", context, async () =>
    {
        var payload = new
        {
            assignmentId = Guid.NewGuid(),
            comment = "Нагрузочный тест",
            passedAt = DateTime.UtcNow
        };

        var request = Http.CreateRequest("POST", "/record")
            .WithJsonBody(payload);

        var response = await httpClient.SendRequest(request);
        return response;
    });

    var step4 = await Step.Run("GET /reports", context, async () =>
    {
        var request = Http.CreateRequest("GET", "/reports");
        var response = await httpClient.SendRequest(request);
        return response;
    });

    return Response.Ok();
})
.WithInit(init)
.WithWarmUpDuration(TimeSpan.FromSeconds(10))
.WithLoadSimulations(
    Simulation.KeepConstant(copies: 50, during: TimeSpan.FromMinutes(2))
);

NBomberRunner
    .RegisterScenarios(scenario)
    .Run();