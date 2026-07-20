//using Library;
//using Admin;


//class RegServices
//{
//    public static void AdminOrUser()
//    {
//        Console.WriteLine(
//            "1 - Enter as admin" +
//            "2 - Enter as user");
//    }

//    public static void SignORLog()
//    {
//        Console.WriteLine(
//            "1 - Log in" +
//            "2 - Sign in");    
//    }

//    public static string GetChoice(Action act)
//    {
//        act();

//        string choice;
//        while (true)
//        {
//            Console.Write("Enter your choice(1-2): ");

//            choice = Console.ReadLine()!;

//            if (choice is "1" or "2")
//                break;

//            Console.WriteLine("Enter valid data!");
//        }

//        return choice;
//    }
//}


//class Program
//{
//    public static void Main()
//    {
//        string choice = RegServices.GetChoice(RegServices.AdminOrUser);
//        QuizStorage.Load();

//        switch (choice)
//        {
//            case "1":
//                if (RegisterService.IsAdminLogInValid()) AdminProgram.StartProgram();
//                else Console.WriteLine("Invalid login data!");
//                break;
//            case "2":
//                if(RegisterService.IsLogInValid())
//                {

//                }
//                Console.WriteLine("Invalid login");
//                break;
//        }
//    }






//}
