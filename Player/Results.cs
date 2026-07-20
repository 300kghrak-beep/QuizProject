namespace Player
{
    public struct Result
    {
        public string Login { get; set; }
        public string QuizName { get; set; }
        public int Score { get; set; }

        public Result(string login, string quizName, int score)
        {
            Login = login;
            QuizName = quizName;
            Score = score;
        }
    }
}
