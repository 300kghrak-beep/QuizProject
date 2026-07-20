namespace Admin
{
    internal abstract class QuizServices
    {
        public static void AddQuiz()
        {
            string name = QuizStorage.CreateQuizName();
            Quiz? quiz = QuizStorage.CreateWholeQuiz(name);
            if (quiz != null)
            {
                QuizStorage.AddQuiz(quiz);
                return;
            }
            Console.WriteLine("Quiz with this name already exists!");
        }

        public static bool RemoveQuiz()
        {
            Quiz? quiz = QuizStorage.GetByName();
            if (quiz != null) QuizStorage.RemoveQuiz(quiz);
            return quiz != null;
        }
        
        public static void RenameQuiz()
        {
            QuizStorage.EditQuizName();
        }

        public static bool ChangeQuizQuestions()
        {
            Quiz? quiz = QuizStorage.GetByName();
            if (quiz != null)
            {
                QuizStorage.EditQuizQuestion(quiz);
                return true;
            }

            return false;
        }
    }
}