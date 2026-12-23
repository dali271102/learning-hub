namespace LearnHub.Models;

public class QuizAttempt
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int QuizId { get; set; }
    public int Score { get; set; }
    public int Total { get; set; }
    public int Percent { get; set; }
    public DateTime TakenOn { get; set; } = DateTime.Now;
}

public class QuestionResult
{
    public Question Question { get; set; } = null!;
    public string? Chosen { get; set; }
}

public class QuizResultVm
{
    public Quiz Quiz { get; set; } = null!;
    public int Score { get; set; }
    public int Total { get; set; }
    public int Percent { get; set; }
    public List<QuestionResult> Items { get; set; } = new();
}
