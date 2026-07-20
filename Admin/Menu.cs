namespace Admin
{
    public abstract class AdminProgram
    {
        private static void ShowMenu()
        {
            Console.WriteLine("1 - Add quiz");
            Console.WriteLine("2 - Remove quiz");
            Console.WriteLine("3 - Rename quiz");
            Console.WriteLine("4 - Change quiz questions");
            Console.WriteLine("5 - Show quizzes");
            Console.WriteLine("0 - Exit");
        }
        public static void StartProgram()
        {
            while (true)
            {
                ShowMenu();

                int choice;
                Console.Write("Choose(0-5): ");

                while (true)
                {
                    if (int.TryParse(Console.ReadLine(), out choice))
                    {
                        if (choice is >= 0 and <= 5)
                        {
                            break;
                        }
                        Console.WriteLine("Enter number from 0 to 5!");
                        continue;
                    }
                    Console.WriteLine("Enter valid data!");
                }

                if (choice == 0)
                {
                    break;
                }

                switch (choice)
                {
                    case 1:
                        QuizServices.AddQuiz();
                        QuizStorage.Save();
                        break;
                    case 2:
                        if (QuizServices.RemoveQuiz())
                        {
                            QuizStorage.Save();
                            break;
                        }
                        Console.WriteLine("Such quiz does not exist");
                        break;
                    case 3:
                        QuizServices.RenameQuiz();
                        QuizStorage.Save();
                        break;
                    case 4:
                        if (QuizServices.ChangeQuizQuestions()) QuizStorage.Save();
                        else Console.WriteLine("No quizzes");
                        break;
                    case 5:
                        QuizStorage.ShowQuizes();
                        break;
                }
            }
        }
    }
}