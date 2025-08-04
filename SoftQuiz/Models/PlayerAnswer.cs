namespace SoftQuiz.Models;

public class PlayerAnswer
{
    public int Id { get; set; }

    public int PlayerId { get; set; }
    public Player Player { get; set; }

    public string QuestionText { get; set; } = string.Empty;

    public string SelectedAnswerText { get; set; } = string.Empty;

    public string CorrectAnswerText { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }
}
