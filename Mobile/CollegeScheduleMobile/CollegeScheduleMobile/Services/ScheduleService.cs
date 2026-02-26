using System.Text.Json;
using CollegeScheduleMobile.Models; 

namespace CollegeScheduleMobile.Services; 

public interface IScheduleService
{
    Task<List<ScheduleByDateDto>> GetScheduleAsync(string groupName, DateTime startDate, DateTime endDate);
}

public class ScheduleService : IScheduleService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public ScheduleService()
    {
        var baseUrl = "http://192.168.112.128:5268"; // Ваш IP

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<List<ScheduleByDateDto>> GetScheduleAsync(string groupName, DateTime startDate, DateTime endDate)
    {
        try
        {
            var startStr = startDate.ToString("yyyy-MM-dd");
            var endStr = endDate.ToString("yyyy-MM-dd");
            var url = $"/api/schedule/group/{Uri.EscapeDataString(groupName)}?start={startStr}&end={endStr}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Ошибка: {response.StatusCode}");

            var json = await response.Content.ReadAsStringAsync();
            var schedule = JsonSerializer.Deserialize<List<ScheduleByDateDto>>(json, _jsonOptions);

            return schedule ?? new List<ScheduleByDateDto>();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Не удалось загрузить расписание", ex);
        }
    }
}