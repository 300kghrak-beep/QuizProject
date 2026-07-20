
namespace Admin
{
    using System.Text.Json;
    using System.IO;
    public abstract class QuizStorage
    {
        private static readonly string QuizzesPath = Path.Combine(AppContext.BaseDirectory, "Quizzes", "quizzes.json");
        public static List<Quiz> quizes { get; } = new();

        public static void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(QuizzesPath)!);

            string json = JsonSerializer.Serialize(quizes);

            File.WriteAllText(QuizzesPath, json);
        }

        public static void Load()
        { 
            Directory.CreateDirectory(Path.GetDirectoryName(QuizzesPath)!);
            
            if (!File.Exists(QuizzesPath))
            {
                return;
            }
            
            quizes.Clear();
            
            List<Quiz>? loaded = JsonSerializer.Deserialize<List<Quiz>>(File.ReadAllText(QuizzesPath)) ?? [];
            
            if (loaded.Count == 0) return;
            
            quizes.AddRange(loaded);
        }

        public static void AddQuiz(Quiz quiz)
        {
            if (!quizes.Contains(quiz))
            {
                quizes.Add(quiz);
            }
        }
        
        public static bool RemoveQuiz(Quiz quiz)
        {
            if (quizes.Contains(quiz))
            {
                quizes.Remove(quiz);
                return true;
            }

            return false;
        }

        public static string CreateQuizName()
        {
            while (true)
            {
                Console.Write("Enter quiz name: ");
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Invalid name!");
                    continue;
                }

                if (quizes.Any(q => q.quizName == name))
                {
                    Console.WriteLine("Quiz with this name already exists.\n" +
                                      "Try another one\n");
                    continue;
                }

                return name;
            }   
        }

        public static Quiz? CreateWholeQuiz(string quizName)
        {
            if (quizes.Any(q => q.quizName == quizName)) return null;
            
            Quiz quiz = new(quizName);

            for (int i = 1; i <= 20; i++)
            {
                Console.WriteLine($"Enter question {i}: ");
                
                quiz.AddQuestion(quiz.MakeQuestion());
            }

            return quiz;
        }

        public static void EditQuizQuestion(Quiz quiz)
        {
            Question question = quiz.GetQuestion();

            string choice;

            Console.WriteLine
               ("1 - Change question name\n" +
                "2 - Change question answer(s)" +
                "3 - Change question correct answer(s)");


            while (true)
            {
                Console.Write("Enter your choice(1-3):");
                choice = Console.ReadLine()!;

                if (choice is "1" or "2" or "3")
                {
                    break;
                }

                Console.WriteLine("Invalid choice!");
            }

            switch (choice)
            {
                case "1":
                    question.RenameQuestion(quiz.CreateQuestionName());
                    break;
                case "2":
                    question.ChangeAnswers(quiz.CreateQuestionAnswers());
                    break;
                case "3":
                    question.ChangeCorrectAnswers(quiz.CreateQuestionCorrectAnswers());
                    break;
            }
        }

        public static Quiz? GetByName()
        {
            if (!ShowQuizes()) return null;
            
            while (true)
            {
                Console.Write("Choose quiz number: ");

                if (int.TryParse(Console.ReadLine(), out int index))
                {
                    if (index < 1 || index > quizes.Count)
                    {
                        Console.WriteLine("Enter valid number!");
                        continue;
                    }

                    --index;
                    return quizes[index];
                }
                Console.WriteLine("Enter correct data!");
            }
        }


        public static void EditQuizName()
        {
            Quiz? quiz = GetByName();

            if (quiz == null)
            {
                return;
            }

            Console.WriteLine("Enter new name");
            string newName = CreateQuizName();

            quiz.Rename(newName);
        }

        public static bool ShowQuizes()
        {
            if (quizes.Count > 0)
            {
                for (int i = 0; i < quizes.Count; i++) Console.WriteLine($"{i + 1}. - {quizes[i].quizName}");
                return true;
            }
            Console.WriteLine("No quizzes"); 
            return false;
        }
    }
}
