using System;

namespace Player;

using Admin;
using Library;
public static class QuizPlay
{
    public static int ChooseQuiz()
    {
        if (!QuizStorage.ShowQuizes()) return -1;
        
        while (true)
        {
            Console.Write("Choose quiz number: ");

            if (int.TryParse(Console.ReadLine(), out int index))
            {
                if (index < 1 || index > QuizStorage.quizes.Count)
                {
                    Console.WriteLine("Enter valid number!");
                    continue;
                }

                index -= 1;
                return index;
            }
            Console.WriteLine("Enter correct data!");
        }
    }


    public static int PlayQuiz(Quiz? quiz)
    {
        if (quiz == null) return -1;

        List<Question> questions = quiz.questions;

        int score = 0;

        for (int i = 0; i < 20; i++)
        {
            Console.WriteLine($"Question {i + 1}:");
            Console.WriteLine(questions[i].Message + "\n");
            if (questions[i].Answers.Count > 0)
            {
                for (int j = 0; j < questions[i].Answers.Count; j++)
                {
                    Console.WriteLine(questions[i].Answers[j]);
                }
            }

            Console.WriteLine();

            switch (questions[i].CorrectAnswers.Count)
            {
                case 1:
                {
                    while (true)
                    {
                        Console.Write("Your answer: ");
                        string? answ = Console.ReadLine();

                        if (answ == null)
                        {
                            Console.WriteLine("\nEnter your answer!\n");
                            continue;
                        }

                        if (answ.ToLower().Trim() is not ("a" or "b" or "c" or "d"))
                        {
                            Console.WriteLine("\nAnswer must be from A to D!\n");
                            continue;
                        }
                      
                        if (answ.ToLower().Trim() == questions[i].CorrectAnswers[0].ToLower().Trim())
                        { 
                            score++;
                        }
                        
                        break;
                    }
                    break;
                }

                default:
                {
                    List<string> answers = new();
                    
                    while (true)
                    {
                        Console.Write("Choose answer number(Enter an empty field to end): ");
                        string? answer = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(answer))
                        {
                            if (answers.Count < 2)
                            {
                                Console.WriteLine("Enter at least 2 question variants!");
                                continue;
                            }
                            
                            if (questions[i].CorrectAnswers.OrderBy(answ => answ).SequenceEqual(answers.OrderBy(answ => answ)))
                                score++;

                            break;
                        }

                        answer = answer.Trim();
                        
                        if (answer is not ("1" or "2" or "3" or "4"))
                        {
                            Console.WriteLine("Enter numbers of question variants!");
                            continue;
                        }
                        
                        if (answers.Any(ans => ans == answer))
                        {
                            Console.WriteLine("You have already chosen this answer!");
                            continue;
                        }

                        answers.Add(answer);
                    }
                    break;
                }
                
            }
        }
        return score;
    }
}



public abstract class GameServices
{
    public static void Menu()
    {
        Console.WriteLine("1 - Play quiz");
        Console.WriteLine("2 - Watch history");
        Console.WriteLine("3 - Watch top 20");
        Console.WriteLine("4 - Change settings");
        Console.WriteLine("5 - Play mixed quiz");
        Console.WriteLine("6 - Exit");
    }

    public static void MainPlayer(RegisterData? user)
    {
        while (true)
        {
            Menu();
            Console.Write("Enter your choice(1-6): ");
            string? choice = Console.ReadLine();

            if (choice == "6") break;

            switch (choice)
            {
                case "1":
                    int quizChoice = QuizPlay.ChooseQuiz();
                    if (quizChoice == -1) continue;
                        
                    int score = QuizPlay.PlayQuiz(QuizStorage.quizes[quizChoice]);
                    Result result = new(user.Login, QuizStorage.quizes[quizChoice].quizName, score);
                    Console.WriteLine("Your score - " + score);
                    
                    PlayerResults.AddResult(result);
                    PlayerResults.Save();
                    break;
                case "2":
                    Console.Write("1 - Watch definite quiz history\n" +
                                  "2 - Watch all\n" +
                                  "Your choice: ");
                    
                    string? defOrAll = Console.ReadLine();

                    if (defOrAll is not "1" and not "2")
                    {
                        Console.WriteLine("Invalid choice!");
                        break;
                    }
                    
                    if (defOrAll == "2")
                    {
                        List<Result> results = Rating.GetResults(user.Login);

                        for (int i = 0; i < results.Count; i++)
                        {
                            Console.WriteLine("\nLogin: " + results[i].Login);
                            Console.WriteLine("Quiz name: " + results[i].QuizName);
                            Console.WriteLine("Score: " + results[i].Score);
                            Console.WriteLine();
                        }
                        break;
                    }
                    
                    int index = QuizPlay.ChooseQuiz();

                    if (index == -1) break;
                    
                    string quizName = QuizStorage.quizes[index].quizName;
                    
                    
                    List<Result> playerResults = Rating.GetResults(user.Login, quizName);
                    for (int i = 0; i < playerResults.Count; i++)
                    {
                        Console.WriteLine($"{i + 1} Score: " + playerResults[i].Score);
                        Console.WriteLine();
                    }
                    
                    break;
                case "3":
                    int quizTopTwentyIndex = QuizPlay.ChooseQuiz();

                    if (quizTopTwentyIndex == -1) break;
                    
                    string quizNameToShowTop20 = QuizStorage.quizes[quizTopTwentyIndex].quizName;
                    
                    List<Result>? topTwentyResults = Rating.GetTopTwenty(quizNameToShowTop20);

                    if (topTwentyResults == null)
                    {
                        Console.WriteLine("Such quiz does not exist");
                        break;
                    }
                    
                    for (int i = 0; i < topTwentyResults.Count; i++)
                    {
                        Console.WriteLine("\nLogin: " + topTwentyResults[i].Login);
                        Console.WriteLine("Quiz name: " + topTwentyResults[i].QuizName);
                        Console.WriteLine("Score: " + topTwentyResults[i].Score);
                        Console.WriteLine();
                    }

                    break;
                case "4":
                    Console.WriteLine("1 - Change password\n" +
                                      "2 - Change birthdate\n");
                        
                    Console.Write("Enter your choice(1-2): ");

                    string changeDataChoice = Console.ReadLine()!;

                    if (changeDataChoice == "1")
                    {
                        string newPassword;
                        while (true)
                        {
                            newPassword = RegisterService.SetAndGetPassword("new");
                            if (newPassword == user.Password)
                            {
                                Console.WriteLine("Password is the same!");
                                continue;
                            }
                            break;
                        }
                        user.Password = newPassword;
                        RegisterStorage.Save();
                    }
                    else if (changeDataChoice == "2")
                    {
                        DateTime time;

                        while (true)
                        {
                            time = RegisterService.SetAndGetBirthDate("new");

                            if (time == user.Birthdate)
                            {
                                Console.WriteLine("Birthdates are the same!");
                                continue;
                            }

                            break;
                        }
                        user.Birthdate = time;
                    }
                        
                    QuizStorage.Save();
                    break;
                case "5":
                    List<Quiz> quizzes = RandomQuizGame.GetQuizzes();

                    if (quizzes.Count < 2)
                    {
                        Console.WriteLine("Sorry, there are too a few quizzes to start a mix quiz");
                        break;
                    }
                        
                    Quiz? quiz = RandomQuizGame.Randomize(quizzes);
                        
                    if (quiz != null)
                    {   
                        int mixedQuizScore = QuizPlay.PlayQuiz(quiz);
                        Console.WriteLine("Your score - " + mixedQuizScore);
                        
                        Result mixedQUizResult = new Result(user.Login, "Mixed Quiz", mixedQuizScore);
                        
                        PlayerResults.AddResult(mixedQUizResult);
                        PlayerResults.Save();
                    }
                    break;
                default:
                    Console.WriteLine("Invalid choice");
                    continue;
            }
        }
    }
}