using System.ComponentModel.DataAnnotations;

namespace LearnHub.Models;

public class Lesson
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = "";

    [Required, DataType(DataType.MultilineText), Display(Name = "Description")]
    public string Content { get; set; } = "";

    [Display(Name = "Lesson type")]
    public string Type { get; set; } = "Video";

    [Display(Name = "Video link")]
    public string? VideoUrl { get; set; }

    public string? PdfFile { get; set; }

    [Range(1, 200), Display(Name = "Order")]
    public int Position { get; set; } = 1;

    [Display(Name = "Course")]
    public int CourseId { get; set; }
    public Course? Course { get; set; }
}
