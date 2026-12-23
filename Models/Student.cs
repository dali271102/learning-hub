using System.ComponentModel.DataAnnotations;

namespace LearnHub.Models;

public class Student
{
    public int Id { get; set; }

    [Required, StringLength(100), Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";
}
