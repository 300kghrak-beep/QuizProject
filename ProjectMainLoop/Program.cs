using Admin;
using Library;
using Player;

class Program
{
    static void Main()
    {
        QuizStorage.Load();
        RegisterStorage.Load();
        PlayerResults.Load();

        if (QuizStorage.quizes.Count == 0)
        {
            QuizLibrary.AddQuizzes();
        }
        
        while (true)
        {
            Library.RegServices.AdminOrUser();

            string choice;
            while (true)
            {
                Console.Write("Enter your choice(1-3): ");

                choice = Console.ReadLine()!;

                if (choice is "1" or "2" or "3")
                    break;

                Console.WriteLine("Enter valid data!");
            }

            if (choice == "3") break;

            switch (choice)
            {
                case "1":
                    if (RegisterService.IsAdminLogInValid()) AdminProgram.StartProgram();
                    else Console.WriteLine("Invalid log in data!");
                    break;
                case "2":
                    string signorlog = RegServices.GetChoice(RegServices.SignOrLog);

                    RegisterData? registerData;

                    if (signorlog == "1")
                    {
                        if (!RegisterService.IsLogInValid(out registerData))
                        { 
                            Console.WriteLine("Invalid log in data!");
                            continue;
                        }
                    }
                    else
                    {
                        RegisterData data = RegisterService.SignIn();
                        RegisterStorage.AddRegData(data);
                        RegisterStorage.Save();
                        registerData = data;
                    }
                    
                    GameServices.MainPlayer(registerData);
                    break;
            }
        }
    }
}


// Login: ADMIN@73
// Password: SECRET_PASS_WORD_ADMIN_73
