namespace LearnHub.Models;

public class ProgressItem
{
    public Enrollment Enrollment { get; set; } = null!;
    public int Total { get; set; }
    public int Done { get; set; }
    public Lesson? Next { get; set; }
}
