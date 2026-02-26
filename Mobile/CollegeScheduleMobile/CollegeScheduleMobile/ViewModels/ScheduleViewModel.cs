using System.Collections.ObjectModel;
using System.Windows.Input;
using CollegeScheduleMobile.Models; // Изменить
using CollegeScheduleMobile.Services; // Изменить
using CollegeScheduleMobile.Utils; // Изменить

namespace CollegeScheduleMobile.ViewModels; // Изменить

public class ScheduleViewModel : BaseViewModel
{
    private readonly IScheduleService _scheduleService;
    private string _selectedGroup = "ИС-12";
    private bool _isLoading;
    private string _errorMessage = string.Empty;

    public ObservableCollection<ScheduleByDateDto> Schedule { get; } = new();

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public ICommand LoadScheduleCommand { get; }

    public ScheduleViewModel()
    {
        _scheduleService = new ScheduleService();
        LoadScheduleCommand = new Command(async () => await LoadScheduleAsync());

        // Автозагрузка при создании
        Task.Run(async () => await LoadScheduleAsync());
    }

    private async Task LoadScheduleAsync()
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            MainThread.BeginInvokeOnMainThread(() => Schedule.Clear());

            var (start, end) = DateUtils.GetCurrentWeekRange();
            var startDate = DateTime.Parse(start);
            var endDate = DateTime.Parse(end);

            var schedule = await _scheduleService.GetScheduleAsync(_selectedGroup, startDate, endDate);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                foreach (var day in schedule)
                {
                    Schedule.Add(day);
                }
            });
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}