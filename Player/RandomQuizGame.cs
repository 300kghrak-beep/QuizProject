namespace Player;
using Admin;

abstract class RandomQuizGame
{
    private static void Show(List<Quiz> quizzesToShow)
    {
        int counter = 1;
        for (int i = 0; i < quizzesToShow.Count; i++)
        {
            Console.WriteLine($"{counter}. {quizzesToShow[i].quizName}");
            ++counter;
        }
    }
    
    public static List<Quiz> GetQuizzes()
    {
        if (QuizStorage.quizes.Count < 2) return [];

        List<Quiz> quizzes = new List<Quiz>();
        Console.WriteLine("\nChoose quiz to add to random quiz\n" +
                          "To stop enter an empty field\n" +
                          "Remember, there should be at least 2 quizzes\n");
        
       
        
        while (true)
        {
            List<Quiz> availableQuizzes = (from q in QuizStorage.quizes
                where quizzes.All(quiz => quiz.quizName != q.quizName)
                select q).ToList();

            if (availableQuizzes.Count == 0) break;
            
            
            Show(availableQuizzes);
            
            Console.Write($"Choose to add(1-{availableQuizzes.Count}): ");

            string? quizChoiceToAdd = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(quizChoiceToAdd))
            {
                if (quizzes.Count < 2)
                {
                    Console.WriteLine("You should add at least 2 quizzes.");
                    continue;
                }

                break;
            }

          
            if (int.TryParse(quizChoiceToAdd, out int choice))
            {
                if (choice >= 1 && choice <= availableQuizzes.Count)
                {
                    quizzes.Add(availableQuizzes[choice - 1]);
                    continue;
                }
                Console.WriteLine("Invalid quiz number choice!");
            }
        }
        
        return quizzes;
    }

    public static Quiz? Randomize(List<Quiz> quizzesToRandomize)
    {
        if (quizzesToRandomize.Count < 2)
            return null;

        Random random = new Random();

        Quiz mixedQuiz = new Quiz("Mixed Quiz");

        int totalQuestions = quizzesToRandomize.Count * 20;
        
        int randomQuestion;
        List<int> usedQuestions = new List<int>();
        for (int i = 0; i < 20; i++)
        {
            randomQuestion = random.Next(1, totalQuestions + 1);
            while (usedQuestions.Any(r => r == randomQuestion))
            {
                randomQuestion = random.Next(1, totalQuestions + 1);
            }
            
            Question question = quizzesToRandomize[(randomQuestion - 1) / 20].questions[(randomQuestion - 1) % 20];

            mixedQuiz.AddQuestion(question);
            usedQuestions.Add(randomQuestion);
        }

        return mixedQuiz;
    }
}