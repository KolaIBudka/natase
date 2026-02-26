namespace CollegeScheduleMobile.Models;

public class ScheduleByDateDto
{
    public string LessonDate { get; set; } = string.Empty; // ISO: "2026-01-12"
    public string Weekday { get; set; } = string.Empty;
    public List<LessonDto> Lessons { get; set; } = new();
}