using System.Text.Json;
using AkilliYapiHesaplama.Models;

namespace AkilliYapiHesaplama.Services;

public static class ReportStorageService
{
    private static readonly string FilePath =
        Path.Combine(FileSystem.AppDataDirectory, "saved_reports.json");

    public static async Task<List<SavedReport>> GetReportsAsync()
    {
        if (!File.Exists(FilePath))
            return new List<SavedReport>();

        string json = await File.ReadAllTextAsync(FilePath);

        if (string.IsNullOrWhiteSpace(json))
            return new List<SavedReport>();

        return JsonSerializer.Deserialize<List<SavedReport>>(json) ?? new List<SavedReport>();
    }

    public static async Task SaveReportAsync(SavedReport report)
    {
        var reports = await GetReportsAsync();

        reports.Insert(0, report);

        string json = JsonSerializer.Serialize(reports, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(FilePath, json);
    }

    public static async Task DeleteReportAsync(string reportId)
    {
        var reports = await GetReportsAsync();

        var report = reports.FirstOrDefault(x => x.Id == reportId);

        if (report == null)
            return;

        reports.Remove(report);

        string json = JsonSerializer.Serialize(reports, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(FilePath, json);
    }
}