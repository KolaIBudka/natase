namespace CollegeScheduleMobile.Models;

public class LessonDto
{
    public int LessonNumber { get; set; }
    public string Time { get; set; } = string.Empty;
    public Dictionary<LessonGroupPart, LessonPartDto> GroupParts { get; set; } = new();

    // Вспомогательное свойство для удобства привязки
    public LessonPartDto GetPart(LessonGroupPart part)
    {
        return GroupParts.TryGetValue(part, out var lessonPart) ? lessonPart : null;
    }
}