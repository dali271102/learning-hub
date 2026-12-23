using System.ComponentModel.DataAnnotations;

namespace LearnHub.Models;

public class Enrollment
{
    public int Id { get; set; }

    [Display(Name = "Student")]
    public int StudentId { get; set; }
    public Student? Student { get; set; }

    [Display(Name = "Course")]
    public int CourseId { get; set; }
    public Course? Course { get; set; }

    [DataType(DataType.Date), Display(Name = "Enrolled on")]
    public DateTime EnrolledOn { get; set; } = DateTime.Today;

    [Range(0, 100), Display(Name = "Progress (%)")]
    public int Progress { get; set; }
}
