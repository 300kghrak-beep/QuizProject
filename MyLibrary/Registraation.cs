using System.Text.Json.Serialization;

namespace Library
{
    using System.Text.Json;
    public abstract class AdminAuth
    {
        private const string Login = "ADMIN@73";
        private const string Password = "SECRET_PASS_WORD_ADMIN_73";

        public static bool LoginMatches(string login, string password)
        {
            return login == Login && password == Password;
        }
    }

    public class RegisterData
    {
        public string? Login { get; set; }
        public string? Password { get; set; }
        public DateTime Birthdate { get; set; }

        public RegisterData(string? login, string? password, DateTime birthdate)
        {
            Login = login;
            Password = password;
            Birthdate = birthdate;
        }

        public static bool Equals(RegisterData data, RegisterData other)
        {
            return other.Login == data.Login &&
                   other.Password == data.Password &&
                   other.Birthdate == data.Birthdate;
        }
    }

    public abstract class RegisterStorage
    {
        internal static List<RegisterData> regData = [];

        private static readonly string path = Path.Combine(AppContext.BaseDirectory, "Logins", "logins.json");

        public static bool Exists(string? userLogin)
        {
            if (userLogin == null) return false;
            return regData.Any(n => n.Login == userLogin);
        }

        public static bool Matсhes(string? userLogin, string? userPassword)
        {
            if (userLogin == null || userPassword == null) return false;

            return regData.Any(n =>
                n.Login == userLogin &&
                n.Password == userPassword);
        }

        public static bool AddRegData(RegisterData data)
        {
            if (regData.Any(n => n.Login == data.Login)) return false;
            regData.Add(data);
            return true;
        }

        public static bool RemoveRegisterData(RegisterData data)
        {
            RegisterData? found = regData.FirstOrDefault(n => n.Login == data.Login);

            if (found is null) return false;

            regData.Remove(found);
            return true;
        }

        public static void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            if (regData.Count != 0)
            {
                string jsonDataToWrite = JsonSerializer.Serialize(regData);
                File.WriteAllText(path, jsonDataToWrite);
            }
        }

        public static void Load()
        {
            try
            {
                string jsonDataToLoad = File.ReadAllText(path);
                regData = JsonSerializer.Deserialize<List<RegisterData>>(jsonDataToLoad) ?? [];
            }
            catch (FileNotFoundException)
            {
                regData = [];
            }
        }
    }

    public class RegisterService
    {
        public static DateTime SetAndGetBirthDate(string data)
        {
            int year, month, day;
            while (true)
            {
                Console.Write($"{data} Day: ");
                while (!int.TryParse(Console.ReadLine(), out day)) { }

                Console.Write($"{data} Month: ");
                while (!int.TryParse(Console.ReadLine(), out month)) { }

                Console.Write($"{data} Year: ");
                while (!int.TryParse(Console.ReadLine(), out year)) { }

                if (DateTime.TryParse($"{year}-{month}-{day}", out DateTime birth))
                    return birth;

                Console.WriteLine("Invalid date.");
            }
        }


        public static string SetAndGetPassword(string data)
        {
            while (true)
            {
                Console.Write($"Enter {data} password: ");
                string? password = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(password))
                {
                    Console.WriteLine("Password can't be empty");
                    continue;
                }

                if (password.Length < 5)
                {
                    Console.WriteLine("Password can't be shorter than 5 digits");
                    continue;
                }
                return password;
            }
        }

        public static RegisterData SignIn()
        {
            Console.Write("Enter login: ");

            string? login;
            while (RegisterStorage.Exists(login = Console.ReadLine()))
                Console.Write("Such login already exists.\nTry another one: ");


            string password = SetAndGetPassword("");

            return new(login, password, SetAndGetBirthDate(""));
        }

        public static bool IsLogInValid(out RegisterData? data)
        {
            Console.Write("Login: ");
            string login = Console.ReadLine()!;

            if (!RegisterStorage.Exists(login))
            {
                data = null;
                return false;
            }

            Console.Write("Enter password: ");
            string password = Console.ReadLine()!;

            data = RegisterStorage.regData.FirstOrDefault(user => user.Login == login && user.Password == password);

            return data != null;
        }

        public static bool IsAdminLogInValid()
        {
            Console.Write("Login: ");
            string login = Console.ReadLine()!;

            Console.Write("Password: ");
            string password = Console.ReadLine()!;

            return AdminAuth.LoginMatches(login, password);
        }
    }


    public class RegServices
    {
        public static void AdminOrUser()
        {
            Console.WriteLine(
                "1 - Enter as admin\n" +
                "2 - Enter as user\n" +
                "3 - Exit");
        }

        public static void SignOrLog()
        {
            Console.WriteLine(
                "1 - Log in\n" +
                "2 - Sign in");
        }

        public static string GetChoice(Action act)
        {
            act();

            string choice;
            while (true)
            {
                Console.Write("Enter your choice(1-2): ");

                choice = Console.ReadLine()!;

                if (choice is "1" or "2")
                    break;

                Console.WriteLine("Enter valid data!");
            }

            return choice;
        }
    }


}