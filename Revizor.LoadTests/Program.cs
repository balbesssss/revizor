using System.Globalization;
using System.Text.Json;
using NBomber.Contracts;
using NBomber.Contracts.Stats;
using NBomber.CSharp;
using NBomber.Http.CSharp;

// ── Настройки ────────────────────────────────────────────────
const string BaseUrl = "http://localhost:5196";

// admin
const string AdminFirst = "admin";
const string AdminSecond = "admin";
const string AdminLast = "admin";
const string AdminPassword = "admin123";

// revizor4 (указан в назначении, поэтому его userId валиден для POST /record)
const string RevFirst = "revizor4";
const string RevSecond = "revizor4";
const string RevLast = "revizor4";
const string RevPassword = "revizorr"; // замените на реальный пароль

// ── Общие помощники ─────────────────────────────────────────
static async Task<string> LoginAsync(HttpClient client, string first, string second, string last, string password)
{
    var req = Http.CreateRequest("POST", "/service/login")
        .WithJsonBody(new { firstName = first, secondName = second, lastName = last, password = password});

    var resp = await client.SendRequest(req);
    var body = await resp.Payload.Value.Content.ReadAsStringAsync();

    if (resp.IsError)
        throw new Exception($"Login {first} failed: {resp.StatusCode}. Body: {body}");

    using var doc = JsonDocument.Parse(body);
    return doc.RootElement.GetProperty("data").GetProperty("accessToken").GetString()
           ?? throw new Exception("accessToken не найден");
}

static async Task<(string planAssigmentId, string userId)> GetCurrentAssignmentAsync(HttpClient client, string token)
{
    var req = Http.CreateRequest("GET", "/plan-assigment/current")
        .WithHeader("Authorization", $"Bearer {token}");

    var resp = await client.SendRequest(req);
    var body = await resp.Payload.Value.Content.ReadAsStringAsync();

    if (resp.IsError)
        throw new Exception($"GET /plan-assigment/current failed: {resp.StatusCode}. Body: {body}");

    using var doc = JsonDocument.Parse(body);
    var assigments = doc.RootElement.GetProperty("data").GetProperty("assigments");
    if (assigments.GetArrayLength() == 0)
        throw new Exception("Нет активных назначений.");

    var first = assigments[0];
    var planAssigmentId = first.GetProperty("id").GetString()!;
    var revizors = first.GetProperty("revizors");
    var userId = revizors.GetArrayLength() > 0
        ? revizors[0].GetProperty("id").GetString()!
        : throw new Exception("В назначении нет ревизоров.");

    return (planAssigmentId, userId);
}

// ── Сценарий 1: admin ───────────────────────────────────────
using var adminClient = Http.CreateDefaultClient();
adminClient.BaseAddress = new Uri(BaseUrl);

string adminToken = string.Empty;

var adminInit = async (IScenarioInitContext context) =>
{
    adminToken = await LoginAsync(adminClient, AdminFirst, AdminSecond, AdminLast, AdminPassword);
    Console.WriteLine($"[ADMIN INIT] token: {adminToken[..Math.Min(20, adminToken.Length)]}...");
};

var adminScenario = Scenario.Create("Admin_Scenario", async context =>
{
    var step1 = await Step.Run("ADMIN GET /plan", context, async () =>
    {
        var req = Http.CreateRequest("GET", "/plan")
            .WithHeader("Authorization", $"Bearer {adminToken}");
        return await adminClient.SendRequest(req);
    });

    var step2 = await Step.Run("ADMIN GET /users", context, async () =>
    {
        var req = Http.CreateRequest("GET", "/users")
            .WithHeader("Authorization", $"Bearer {adminToken}");
        return await adminClient.SendRequest(req);
    });

    var step3 = await Step.Run("ADMIN GET /plan-assigment/current", context, async () =>
    {
        var req = Http.CreateRequest("GET", "/plan-assigment/current")
            .WithHeader("Authorization", $"Bearer {adminToken}");
        return await adminClient.SendRequest(req);
    });

    return Response.Ok();
})
.WithInit(adminInit)
.WithWarmUpDuration(TimeSpan.FromSeconds(3))
.WithLoadSimulations(
    Simulation.KeepConstant(copies: 5, during: TimeSpan.FromSeconds(20))
);

// ── Сценарий 2: revizor4 ────────────────────────────────────
using var revClient = Http.CreateDefaultClient();
revClient.BaseAddress = new Uri(BaseUrl);

string revToken = string.Empty;
string planAssigmentId = string.Empty;
string revizorUserId = string.Empty;

var revInit = async (IScenarioInitContext context) =>
{
    revToken = await LoginAsync(revClient, RevFirst, RevSecond, RevLast, RevPassword);
    Console.WriteLine($"[REV INIT] token: {revToken[..Math.Min(20, revToken.Length)]}...");

    (planAssigmentId, revizorUserId) = await GetCurrentAssignmentAsync(revClient, revToken);
    Console.WriteLine($"[REV INIT] planAssigmentId={planAssigmentId}, userId={revizorUserId}");
};

var revScenario = Scenario.Create("Revizor_Scenario", async context =>
{
    var step1 = await Step.Run("REV GET /plan", context, async () =>
    {
        var req = Http.CreateRequest("GET", "/plan")
            .WithHeader("Authorization", $"Bearer {revToken}");
        return await revClient.SendRequest(req);
    });

    var step2 = await Step.Run("REV GET /plan-assigment/current", context, async () =>
    {
        var req = Http.CreateRequest("GET", "/plan-assigment/current")
            .WithHeader("Authorization", $"Bearer {revToken}");
        return await revClient.SendRequest(req);
    });

    var step3 = await Step.Run("REV POST /record", context, async () =>
    {
        var payload = new
        {
            planAssigmentId,
            endAt = DateTime.UtcNow.ToString("HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture),
            passageWay = 0
        };

        var req = Http.CreateRequest("POST", "/record")
            .WithHeader("Authorization", $"Bearer {revToken}")
            .WithJsonBody(payload);

        var resp = await revClient.SendRequest(req);

        if (resp.IsError)
        {
            var body = await resp.Payload.Value.Content.ReadAsStringAsync();
            Console.WriteLine($"[REV POST /record] {resp.StatusCode}: {body}");
        }

        return resp;
    });

    return Response.Ok();
})
.WithInit(revInit)
.WithWarmUpDuration(TimeSpan.FromSeconds(3))
.WithLoadSimulations(
    Simulation.KeepConstant(copies: 5, during: TimeSpan.FromSeconds(20))
);

// ── Запуск обоих сценариев ──────────────────────────────────
NBomberRunner
    .RegisterScenarios(adminScenario, revScenario)
    .WithTestName("revizor_mixed_load")
    .WithReportFolder("reports")
    .WithReportFormats(ReportFormat.Html, ReportFormat.Txt, ReportFormat.Csv)
    .Run();