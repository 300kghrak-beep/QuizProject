namespace Admin;
public abstract class QuizLibrary
{
        private static void AddHistory()
        { 
            Quiz quiz = new Quiz("History");
            
            quiz.AddQuestion(new Question( 
                "In which year did World War II begin?", 
                ["A"], 
                ["A) 1939", "B) 1941", "C) 1945", "D) 1918"]
                ));

           quiz.AddQuestion(new Question(
               "Who was the first President of the United States?",
               ["B"],
               ["A) Abraham Lincoln", "B) George Washington", "C) Thomas Jefferson", "D) John Adams"]
           ));

           quiz.AddQuestion(new Question(
               "Which empire built the Colosseum?",
               ["C"],
               ["A) Greek Empire", "B) Ottoman Empire", "C) Roman Empire", "D) Persian Empire"]
           ));

           quiz.AddQuestion(new Question(
               "The French Revolution began in:",
               ["A"],
               ["A) 1789", "B) 1812", "C) 1776", "D) 1804"]
           ));

           quiz.AddQuestion(new Question(
               "Which wall divided Berlin until 1989?",
               ["D"],
               ["A) Roman Wall", "B) Great Wall", "C) Iron Wall", "D) Berlin Wall"]
           ));

           quiz.AddQuestion(new Question(
               "Select events related to Ancient Egypt.",
               ["1", "3"],
               [
                   "1) Construction of the pyramids",
                   "2) Discovery of America",
                   "3) Rule of the pharaohs",
                   "4) French Revolution"
               ]
           ));

           quiz.AddQuestion(new Question(
               "Who discovered America in 1492?",
               ["B"],
               ["A) Vasco da Gama", "B) Christopher Columbus", "C) Ferdinand Magellan", "D) James Cook"]
           ));

           quiz.AddQuestion(new Question(
               "Select the countries that were part of the Allied Powers in World War II.",
               ["1", "2", "4"],
               [
                   "1) United Kingdom",
                   "2) Soviet Union",
                   "3) Germany",
                   "4) United States"
               ]
           ));

           quiz.AddQuestion(new Question(
               "The Cold War was mainly between:",
               ["A"],
               ["A) USA and USSR", "B) Germany and France", "C) China and Japan", "D) Italy and Spain"]
           ));
           
           quiz.AddQuestion(new Question(
               "Who was known as the first Emperor of France?",
               ["C"],
               ["A) Louis XIV", "B) Charlemagne", "C) Napoleon Bonaparte", "D) Julius Caesar"]
           ));
           
           quiz.AddQuestion(new Question(
               "Select inventions of Ancient China.",
               ["1", "2", "4"],
               [
                   "1) Paper",
                   "2) Compass",
                   "3) Steam engine",
                   "4) Gunpowder"
               ]
           ));
           
           quiz.AddQuestion(new Question(
               "The Great Wall is located in:",
               ["D"],
               ["A) India", "B) Japan", "C) Korea", "D) China"]
           ));
           
           quiz.AddQuestion(new Question(
               "Who wrote the Declaration of Independence of the USA?",
               ["B"],
               ["A) George Washington", "B) Thomas Jefferson", "C) Benjamin Franklin", "D) John Adams"]
           ));
           
           quiz.AddQuestion(new Question(
               "Select medieval weapons.",
               ["2", "3", "4"],
               [
                   "1) Rifle",
                   "2) Sword",
                   "3) Bow",
                   "4) Spear"
               ]
           ));
           
           quiz.AddQuestion(new Question(
               "The Renaissance began in:",
               ["A"],
               ["A) Italy", "B) France", "C) England", "D) Germany"]
           ));
           
           quiz.AddQuestion(new Question(
               "Who was the last Russian Emperor?",
               ["C"],
               ["A) Peter I", "B) Ivan IV", "C) Nicholas II", "D) Alexander II"]
           ));
           
           quiz.AddQuestion(new Question(
               "Select famous ancient civilizations.",
               ["1", "2", "4"],
               [
                   "1) Egypt",
                   "2) Mesopotamia",
                   "3) Canada",
                   "4) Greece"
               ]
           ));
           
           quiz.AddQuestion(new Question(
               "The Industrial Revolution first began in:",
               ["B"],
               ["A) France", "B) England", "C) Russia", "D) Spain"]
           ));
           
           quiz.AddQuestion(new Question(
               "Who crossed the Alps with elephants?",
               ["A"],
               ["A) Hannibal", "B) Caesar", "C) Alexander the Great", "D) Augustus"]
           ));
           
           quiz.AddQuestion(new Question(
               "Select countries that were part of the Axis Powers.",
               ["2", "3", "4"],
               [
                   "1) Canada",
                   "2) Germany",
                   "3) Italy",
                   "4) Japan"
               ]
           ));

           QuizStorage.AddQuiz(quiz);
        }

        private static void AddGeography()
        {
            Quiz quiz = new Quiz("Geography");

           quiz.AddQuestion(new Question(
               "What is the largest continent?",
               ["B"],
               ["A) Africa", "B) Asia", "C) Europe", "D) North America"]
           ));
           quiz.AddQuestion(new Question(
               "What is the capital of France?",
               ["C"],
               ["A) Berlin", "B) Madrid", "C) Paris", "D) Rome"]
           ));
           quiz.AddQuestion(new Question(
               "Which ocean is the largest?",
               ["A"],
               ["A) Pacific Ocean", "B) Atlantic Ocean", "C) Indian Ocean", "D) Arctic Ocean"]
           ));
           quiz.AddQuestion(new Question(
               "Mount Everest is located in:",
               ["D"],
               ["A) Japan", "B) India", "C) China", "D) Nepal"]
           ));
           quiz.AddQuestion(new Question(
               "Which river is the longest in the world?",
               ["B"],
               ["A) Amazon", "B) Nile", "C) Yangtze", "D) Mississippi"]
           ));
           quiz.AddQuestion(new Question(
               "Select European countries.",
               ["1", "2", "4"],
               [
                   "1) Germany",
                   "2) Italy",
                   "3) Brazil",
                   "4) Spain"
               ]
           ));
           quiz.AddQuestion(new Question(
               "Which desert is the largest hot desert?",
               ["C"],
               ["A) Gobi", "B) Kalahari", "C) Sahara", "D) Atacama"]
           ));
           quiz.AddQuestion(new Question(
               "Select countries located in South America.",
               ["1", "2", "4"],
               [
                   "1) Argentina",
                   "2) Chile",
                   "3) Mexico",
                   "4) Brazil"
               ]
           ));
           quiz.AddQuestion(new Question(
               "Which country has the largest population?",
               ["A"],
               ["A) India", "B) USA", "C) Russia", "D) Brazil"]
           ));
           quiz.AddQuestion(new Question(
               "What is the capital of Canada?",
               ["D"],
               ["A) Toronto", "B) Vancouver", "C) Montreal", "D) Ottawa"]
           ));
           quiz.AddQuestion(new Question(
               "Select islands.",
               ["2", "3", "4"],
               [
                   "1) Alps",
                   "2) Greenland",
                   "3) Madagascar",
                   "4) Iceland"
               ]
           ));
           quiz.AddQuestion(new Question(
               "Which country is known as the Land of the Rising Sun?",
               ["B"],
               ["A) China", "B) Japan", "C) Thailand", "D) South Korea"]
           ));
           quiz.AddQuestion(new Question(
               "Which is the smallest continent?",
               ["D"],
               ["A) Europe", "B) Antarctica", "C) South America", "D) Australia"]
           ));
           quiz.AddQuestion(new Question(
               "Select African countries.",
               ["1", "3", "4"],
               [
                   "1) Egypt",
                   "2) Peru",
                   "3) Kenya",
                   "4) Nigeria"
               ]
           ));
           quiz.AddQuestion(new Question(
               "What is the capital of Australia?",
               ["A"],
               ["A) Canberra", "B) Sydney", "C) Melbourne", "D) Brisbane"]
           ));
           quiz.AddQuestion(new Question(
               "Which sea separates Europe and Africa?",
               ["C"],
               ["A) Black Sea", "B) Baltic Sea", "C) Mediterranean Sea", "D) Red Sea"]
           ));
           quiz.AddQuestion(new Question(
               "Select countries that border Germany.",
               ["1", "2", "4"],
               [
                   "1) France",
                   "2) Poland",
                   "3) Portugal",
                   "4) Austria"
               ]
           ));
           quiz.AddQuestion(new Question(
               "Which country has the most time zones?",
               ["B"],
               ["A) Russia", "B) France", "C) USA", "D) Australia"]
           ));
           quiz.AddQuestion(new Question(
               "The Equator passes through:",
               ["D"],
               ["A) Canada", "B) Russia", "C) Spain", "D) Ecuador"]
           ));
           quiz.AddQuestion(new Question(
               "Select countries that are completely in Europe.",
               ["1", "2", "3"],
               [
                   "1) Poland",
                   "2) Portugal",
                   "3) Hungary",
                   "4) Kazakhstan"
               ]
           ));
           
           QuizStorage.AddQuiz(quiz);
        }

        private static void AddMath()
        {
        Quiz quiz = new Quiz("Math");

        quiz.AddQuestion(new Question(
            "What is 12 × 8?",
            ["B"],
            ["A) 84", "B) 96", "C) 108", "D) 88"]
        ));

        quiz.AddQuestion(new Question(
            "What is the square root of 144?",
            ["C"],
            ["A) 10", "B) 11", "C) 12", "D) 14"]
        ));

        quiz.AddQuestion(new Question(
            "What is 15% of 200?",
            ["A"],
            ["A) 30", "B) 20", "C) 25", "D) 35"]
        ));

        quiz.AddQuestion(new Question(
            "Solve: 7²",
            ["D"],
            ["A) 42", "B) 45", "C) 56", "D) 49"]
        ));

        quiz.AddQuestion(new Question(
            "What is 100 ÷ 4?",
            ["C"],
            ["A) 20", "B) 30", "C) 25", "D) 40"]
        ));

        quiz.AddQuestion(new Question(
            "Select prime numbers.",
            ["2", "3", "4"],
            ["1) 4", "2) 5", "3) 7", "4) 11"]
        ));

        quiz.AddQuestion(new Question(
            "What is π rounded to two decimal places?",
            ["A"],
            ["A) 3.14", "B) 3.41", "C) 3.04", "D) 3.24"]
        ));

        quiz.AddQuestion(new Question(
            "Select even numbers.",
            ["1", "3", "4"],
            ["1) 2", "2) 9", "3) 12", "4) 18"]
        ));

        quiz.AddQuestion(new Question(
            "What is 9 × 9?",
            ["D"],
            ["A) 72", "B) 90", "C) 99", "D) 81"]
        ));

        quiz.AddQuestion(new Question(
            "Solve: 81 ÷ 9",
            ["B"],
            ["A) 8", "B) 9", "C) 10", "D) 7"]
        ));

        quiz.AddQuestion(new Question(
            "Select perfect squares.",
            ["1", "2", "4"],
            ["1) 16", "2) 25", "3) 18", "4) 49"]
        ));

        quiz.AddQuestion(new Question(
            "What is 13 + 29?",
            ["C"],
            ["A) 40", "B) 41", "C) 42", "D) 43"]
        ));

        quiz.AddQuestion(new Question(
            "What is 5³?",
            ["A"],
            ["A) 125", "B) 25", "C) 75", "D) 100"]
        ));

        quiz.AddQuestion(new Question(
            "Select numbers divisible by 3.",
            ["2", "3", "4"],
            ["1) 10", "2) 12", "3) 21", "4) 27"]
        ));

        quiz.AddQuestion(new Question(
            "Solve: 50 - 18",
            ["B"],
            ["A) 30", "B) 32", "C) 34", "D) 36"]
        ));

        quiz.AddQuestion(new Question(
            "What is 11 × 11?",
            ["C"],
            ["A) 111", "B) 110", "C) 121", "D) 131"]
        ));

        quiz.AddQuestion(new Question(
            "Select fractions less than 1.",
            ["1", "2", "4"],
            ["1) 1/2", "2) 3/4", "3) 5/4", "4) 2/3"]
        ));

        quiz.AddQuestion(new Question(
            "What is the value of 2⁵?",
            ["D"],
            ["A) 16", "B) 24", "C) 30", "D) 32"]
        ));

        quiz.AddQuestion(new Question(
            "Solve: 144 ÷ 12",
            ["A"],
            ["A) 12", "B) 14", "C) 16", "D) 18"]
        ));

        quiz.AddQuestion(new Question(
            "Select odd numbers.",
            ["2", "3", "4"],
            ["1) 8", "2) 5", "3) 11", "4) 19"]
        ));

        QuizStorage.AddQuiz(quiz);
        } 
        
        private static void AddBiology()
        {
        Quiz quiz = new Quiz("Biology");

        quiz.AddQuestion(new Question(
            "What is the basic unit of life?",
            ["A"],
            ["A) Cell", "B) Atom", "C) Tissue", "D) Organ"]
        ));

        quiz.AddQuestion(new Question(
            "Which organ pumps blood through the body?",
            ["C"],
            ["A) Brain", "B) Liver", "C) Heart", "D) Lungs"]
        ));

        quiz.AddQuestion(new Question(
            "Which gas do plants absorb during photosynthesis?",
            ["B"],
            ["A) Oxygen", "B) Carbon dioxide", "C) Nitrogen", "D) Hydrogen"]
        ));

        quiz.AddQuestion(new Question(
            "DNA stands for:",
            ["D"],
            ["A) Dynamic Nuclear Acid", "B) Double Nitrogen Acid", "C) Deoxynitrogen Acid", "D) Deoxyribonucleic Acid"]
        ));

        quiz.AddQuestion(new Question(
            "Which blood cells carry oxygen?",
            ["A"],
            ["A) Red blood cells", "B) White blood cells", "C) Platelets", "D) Plasma"]
        ));

        quiz.AddQuestion(new Question(
            "Select mammals.",
            ["1", "3", "4"],
            ["1) Dolphin", "2) Crocodile", "3) Tiger", "4) Bat"]
        ));

        quiz.AddQuestion(new Question(
            "Which organ is responsible for breathing?",
            ["D"],
            ["A) Kidney", "B) Heart", "C) Stomach", "D) Lungs"]
        ));

        quiz.AddQuestion(new Question(
            "Select parts of a plant.",
            ["1", "2", "4"],
            ["1) Root", "2) Stem", "3) Bone", "4) Leaf"]
        ));

        quiz.AddQuestion(new Question(
            "Which vitamin is mainly produced in the skin under sunlight?",
            ["C"],
            ["A) Vitamin A", "B) Vitamin C", "C) Vitamin D", "D) Vitamin K"]
        ));

        quiz.AddQuestion(new Question(
            "What is the largest organ in the human body?",
            ["B"],
            ["A) Liver", "B) Skin", "C) Brain", "D) Heart"]
        ));

        quiz.AddQuestion(new Question(
            "Select vertebrates.",
            ["2", "3", "4"],
            ["1) Jellyfish", "2) Eagle", "3) Frog", "4) Whale"]
        ));

        quiz.AddQuestion(new Question(
            "Which part of the cell contains genetic material?",
            ["A"],
            ["A) Nucleus", "B) Membrane", "C) Cytoplasm", "D) Ribosome"]
        ));

        quiz.AddQuestion(new Question(
            "Which organ filters blood and produces urine?",
            ["D"],
            ["A) Liver", "B) Pancreas", "C) Spleen", "D) Kidneys"]
        ));

        quiz.AddQuestion(new Question(
            "Select reptiles.",
            ["1", "2", "4"],
            ["1) Snake", "2) Lizard", "3) Whale", "4) Turtle"]
        ));

        quiz.AddQuestion(new Question(
            "Which process allows plants to produce food?",
            ["C"],
            ["A) Respiration", "B) Digestion", "C) Photosynthesis", "D) Fermentation"]
        ));

        quiz.AddQuestion(new Question(
            "Which blood cells fight infections?",
            ["B"],
            ["A) Red blood cells", "B) White blood cells", "C) Platelets", "D) Plasma"]
        ));

        quiz.AddQuestion(new Question(
            "Select organs of the digestive system.",
            ["1", "2", "3"],
            ["1) Stomach", "2) Intestine", "3) Esophagus", "4) Trachea"]
        ));

        quiz.AddQuestion(new Question(
            "Which animal is an amphibian?",
            ["A"],
            ["A) Frog", "B) Eagle", "C) Snake", "D) Shark"]
        ));

        quiz.AddQuestion(new Question(
            "What is the main function of roots?",
            ["D"],
            ["A) Produce seeds", "B) Absorb sunlight", "C) Make flowers", "D) Absorb water and minerals"]
        ));

        quiz.AddQuestion(new Question(
            "Select human senses.",
            ["1", "2", "3", "4"],
            ["1) Sight", "2) Hearing", "3) Taste", "4) Smell"]
        ));

        QuizStorage.AddQuiz(quiz);
        }

        private static void AddCSharp()
        {
        Quiz quiz = new Quiz("C#");

        quiz.AddQuestion(new Question(
            "Which company developed C#?",
            ["B"],
            ["A) Google", "B) Microsoft", "C) Apple", "D) Oracle"]
        ));

        quiz.AddQuestion(new Question(
            "Which keyword is used to create an object?",
            ["A"],
            ["A) new", "B) create", "C) object", "D) class"]
        ));

        quiz.AddQuestion(new Question(
            "Which type is used for whole numbers?",
            ["C"],
            ["A) string", "B) bool", "C) int", "D) double"]
        ));

        quiz.AddQuestion(new Question(
            "Which method is the entry point of a C# console application?",
            ["D"],
            ["A) Start()", "B) Run()", "C) Begin()", "D) Main()"]
        ));

        quiz.AddQuestion(new Question(
            "Which keyword declares a constant value?",
            ["B"],
            ["A) readonly", "B) const", "C) static", "D) fixed"]
        ));

        quiz.AddQuestion(new Question(
            "Select value types.",
            ["1", "2", "4"],
            ["1) int", "2) double", "3) string", "4) bool"]
        ));

        quiz.AddQuestion(new Question(
            "Which class is used to write text to the console?",
            ["A"],
            ["A) Console", "B) Stream", "C) File", "D) Writer"]
        ));

        quiz.AddQuestion(new Question(
            "Select loop statements.",
            ["1", "2", "3"],
            ["1) for", "2) while", "3) foreach", "4) when"]
        ));

        quiz.AddQuestion(new Question(
            "Which operator checks equality?",
            ["C"],
            ["A) =", "B) !=", "C) ==", "D) =>"]
        ));

        quiz.AddQuestion(new Question(
            "Which collection stores key-value pairs?",
            ["D"],
            ["A) List", "B) Queue", "C) Stack", "D) Dictionary"]
        ));

        quiz.AddQuestion(new Question(
            "Select access modifiers.",
            ["1", "2", "4"],
            ["1) public", "2) private", "3) include", "4) protected"]
        ));

        quiz.AddQuestion(new Question(
            "Which keyword is used for inheritance?",
            ["B"],
            ["A) implements", "B) :", "C) extends", "D) inherits"]
        ));

        quiz.AddQuestion(new Question(
            "Which keyword creates an interface?",
            ["A"],
            ["A) interface", "B) abstract", "C) struct", "D) delegate"]
        ));

        quiz.AddQuestion(new Question(
            "Select reference types.",
            ["1", "2", "4"],
            ["1) string", "2) class", "3) int", "4) array"]
        ));

        quiz.AddQuestion(new Question(
            "Which exception class is the base for most exceptions?",
            ["C"],
            ["A) Error", "B) RuntimeException", "C) Exception", "D) Fault"]
        ));

        quiz.AddQuestion(new Question(
            "Which keyword prevents inheritance?",
            ["B"],
            ["A) static", "B) sealed", "C) abstract", "D) readonly"]
        ));

        quiz.AddQuestion(new Question(
            "Select LINQ extension methods.",
            ["1", "2", "4"],
            ["1) Where", "2) Select", "3) Push", "4) OrderBy"]
        ));

        quiz.AddQuestion(new Question(
            "Which namespace contains List<T>?",
            ["A"],
            ["A) System.Collections.Generic", "B) System.Linq", "C) System.IO", "D) System.Text"]
        ));

        quiz.AddQuestion(new Question(
            "Which keyword is used to define a property accessor?",
            ["D"],
            ["A) value", "B) field", "C) return", "D) get"]
        ));

        quiz.AddQuestion(new Question(
            "Select C# accessors.",
            ["1", "2"],
            ["1) get", "2) set", "3) read", "4) write"]
        ));

        QuizStorage.AddQuiz(quiz);
        }

    public static void AddQuizzes()
    {
        AddHistory();
        AddGeography();
        AddMath();
        AddBiology();
        AddCSharp();
        QuizStorage.Save();
    }
}
