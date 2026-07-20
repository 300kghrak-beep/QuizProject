using Admin;

namespace Player
{
    internal class Rating
    {
        public static List<Result>? GetTopTwenty(string quizName)
        {
            if (QuizStorage.quizes.Any(q => q.quizName == quizName) == false)
            {
                return null;
            }

            List<Result> results = new();

            for (int i = 0; i < PlayerResults.results.Count; i++)
            {
                if (PlayerResults.results[i].QuizName == quizName)
                {
                    results.Add(PlayerResults.results[i]);
                }
            }

            if (results.Count < 20)
            {
                results = results.OrderByDescending(n => n.Score).ToList();
                return results;
            }
            
            return results
                .OrderByDescending(n => n.Score)
                .Take(20)
                .ToList();
            
        }

        public static List<Result> GetResults(string login, string? quizName = null)
        {
            List<Result> results = new();

            if (quizName == null)
            {
                for (int i = 0; i < PlayerResults.results.Count; i++)
                {
                    if (PlayerResults.results[i].Login == login)
                    {
                        results.Add(PlayerResults.results[i]);
                    }
                }

                results = results.OrderBy(r => r.QuizName).ThenBy(r => r.Score).ToList();

                return results;
            }

            else
            {
                for (int i = 0; i < PlayerResults.results.Count; i++)
                {
                    if (PlayerResults.results[i].QuizName == quizName
                        &&
                        PlayerResults.results[i].Login == login)
                    {
                        results.Add(PlayerResults.results[i]);
                    }
                }

                results = results.OrderBy(r => r.Score).ToList();

                return results;
            }
        }
    }
}
