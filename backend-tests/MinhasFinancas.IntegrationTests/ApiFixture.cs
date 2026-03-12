using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MinhasFinancas.IntegrationTests;

public sealed class ApiFixture : IAsyncLifetime, IDisposable
{
    private Process? _apiProcess;
    private readonly StringBuilder _output = new();

    public HttpClient Client { get; } = new()
    {
        BaseAddress = new Uri("http://127.0.0.1:5135")
    };

    public async Task InitializeAsync()
    {
        if (await ApiEstaNoAr())
            return;

        var apiProjectPath = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "../../../../api/MinhasFinancas.API/MinhasFinancas.API.csproj"));

        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = $"run --project \"{apiProjectPath}\" --no-restore --no-launch-profile",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        startInfo.Environment["ASPNETCORE_URLS"] = "http://127.0.0.1:5135";

        _apiProcess = new Process { StartInfo = startInfo };

        _apiProcess.OutputDataReceived += (_, e) =>
        {
            if (!string.IsNullOrWhiteSpace(e.Data))
                _output.AppendLine(e.Data);
        };

        _apiProcess.ErrorDataReceived += (_, e) =>
        {
            if (!string.IsNullOrWhiteSpace(e.Data))
                _output.AppendLine(e.Data);
        };

        _apiProcess.Start();
        _apiProcess.BeginOutputReadLine();
        _apiProcess.BeginErrorReadLine();

        var tentativas = 30;

        while (tentativas-- > 0)
        {
            if (await ApiEstaNoAr())
                return;

            await Task.Delay(1000);
        }

        throw new InvalidOperationException(
            $"A API nao subiu em tempo habil.{Environment.NewLine}{_output}");
    }

    public Task DisposeAsync()
    {
        Dispose();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        try
        {
            if (_apiProcess is { HasExited: false })
            {
                _apiProcess.Kill(entireProcessTree: true);
                _apiProcess.WaitForExit(5000);
            }
        }
        catch
        {
        }

        Client.Dispose();
    }

    private async Task<bool> ApiEstaNoAr()
    {
        try
        {
            using var response = await Client.GetAsync("/api/v1/Pessoas");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
