using System.ComponentModel.DataAnnotations;

namespace LearnHub.Models;

public class Course
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = "";

    [Required, StringLength(100)]
    public string Instructor { get; set; } = "";

    [Required, StringLength(30)]
    public string Level { get; set; } = "Beginner";

    [Range(1, 500), Display(Name = "Duration (hours)")]
    public int DurationHours { get; set; }

    [Display(Name = "Category")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
