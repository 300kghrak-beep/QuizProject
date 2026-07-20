namespace Admin;
using System.Text.Json.Serialization;
public class Quiz
{
    
    public List<Question> questions { get; }
    public int Size { get; private set; } = 0;
    public string quizName { get; private set; }

    
    public Quiz(string quizName)
    {
        this.quizName = quizName;
        questions = [];
    }
    
    [JsonConstructor]
    public Quiz(string quizName, List<Question> questions)
    {
        this.questions = questions;
        Size = questions.Count;    
        this.quizName = quizName;
    }

    public void Rename(string name)
    {
        if (!(QuizStorage.quizes.Any(q => q.quizName == name)))
        {
            quizName = name;
        }
    }

    public Question GetQuestion()
    {
        for (int i = 0; i < questions.Count; i++)
        {
            Console.WriteLine($"{i}. {questions[i].Message}");
            Console.WriteLine();
        }

        int index;
        while (true)
        {
            Console.Write("Enter question number: ");

            if (int.TryParse(Console.ReadLine(), out index))
            {
                if (!(index < 0 || index > questions.Count))
                {
                    index--;
                    break;
                }
                Console.WriteLine("Invalid question number!\n" +
                    $"Enter from 1 to {questions.Count}");
                continue;
            }

            Console.WriteLine("Enter valid data!");
        }

        return questions[index];
    }


    public void AddQuestion(Question question)
    {
        if (!questions.Contains(question) && Size < 20)
        {
            questions.Add(question);
            Size++;
        }
    }

    public void RemoveQuestion(Question question)
    {
        if (questions.Contains(question))
        {
            questions.Remove(question);
        }
    }

    public string CreateQuestionName()
    {
        string? text;
        while (true)
        {
            Console.Write("Enter question name: ");
            text = Console.ReadLine();

            if (text == null || text.Trim() == "")
            {
                Console.WriteLine("Question name can't be empty or space!");
                continue;
            }

            if (questions.Any(q => q.Message == text))
            {
                Console.WriteLine("Such question already exists.\nTry another one");
                continue;
            }

            break;
        }
        return text;
    }


    public List<string> CreateQuestionAnswers()
    {
        List<string> answers = new();
        Console.WriteLine("Enter answers(or '-' if question is open-type), to stop enter an empty field\n");

        while (true)
        {
            Console.Write("Enter answer:");

            string? answer = Console.ReadLine();

            if (answer == "-" && !answers.Any()) 
                return answers;

            if (string.IsNullOrWhiteSpace(answer))
            {
                if (answers.Count > 1) break;
                
                Console.WriteLine("Enter at least 2 variants of answers");
                continue;
            }

            answers.Add(answer);
        }

        return answers;
    }

    public List<string> CreateQuestionCorrectAnswers()
    {
        Console.WriteLine("Enter correct answers, to stop enter an empty field\n");

        List<string> correctAnswers = new();
        while (true)
        {
            Console.Write("Enter correct answer:");

            string? correctAnswer = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(correctAnswer))
            {
                if (correctAnswers.Count > 0) break;
                Console.WriteLine("Enter at least 1 correct answer!");
                continue;
            }

            correctAnswers.Add(correctAnswer);
        }

        return correctAnswers;
    }

    public Question MakeQuestion()
    {
        string text = CreateQuestionName();
        List<string> answers = CreateQuestionAnswers();
        List<string> correctAnswers = CreateQuestionCorrectAnswers();
        return new(text, correctAnswers, answers);
    }
    
    
    public override bool Equals(object? obj)
    {
        if (obj is not Quiz quiz)
        {
            return false;
        }

        return quizName == quiz.quizName;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(quizName);
    }
}
