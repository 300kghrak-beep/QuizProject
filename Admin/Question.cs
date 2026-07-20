public class Question
{
    public string Message { get; private set; }
    public List<string> Answers { get; private set; }
    public List<string> CorrectAnswers { get; private set; }


    public Question()
    {
        Message = "";
        Answers = new();
        CorrectAnswers = new();
    }
    
    public Question(string message, List<string> CorrectAnswer, List<string> answers = null)
    {
        this.Message = message;
        this.CorrectAnswers = CorrectAnswer;
        Answers = answers ?? [];
    }

    public void RenameQuestion(string newMessage)
    {
        Message = newMessage;
    }

    public void ChangeAnswers(List<string> answers)
    {
        Answers = answers;
    }

    public void ChangeCorrectAnswers(List<string> correctAnswers)
    {
        CorrectAnswers = correctAnswers;
    }
}