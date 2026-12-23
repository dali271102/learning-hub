using System.ComponentModel.DataAnnotations;

namespace LearnHub.Models;

public class Question
{
    public int Id { get; set; }

    [Required, StringLength(300)]
    public string Text { get; set; } = "";

    [Required, Display(Name = "Option A")] public string OptionA { get; set; } = "";
    [Required, Display(Name = "Option B")] public string OptionB { get; set; } = "";
    [Required, Display(Name = "Option C")] public string OptionC { get; set; } = "";
    [Required, Display(Name = "Option D")] public string OptionD { get; set; } = "";

    [Required, RegularExpression("^[ABCD]$", ErrorMessage = "Use A, B, C or D."), Display(Name = "Correct option (A, B, C or D)")]
    public string CorrectOption { get; set; } = "A";

    [Display(Name = "Quiz")]
    public int QuizId { get; set; }
    public Quiz? Quiz { get; set; }
}
