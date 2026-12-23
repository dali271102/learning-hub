using System.ComponentModel.DataAnnotations;

namespace LearnHub.Models;

public class Quiz
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = "";

    [Display(Name = "Course")]
    public int CourseId { get; set; }
    public Course? Course { get; set; }

    public List<Question> Questions { get; set; } = new();
}
