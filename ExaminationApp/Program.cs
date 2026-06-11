namespace ExaminationApp
{
    public enum Level
    {
        Easy,
        Medium,
        Hard
    }
    public class Question
    {
        public string Header { get; set; }
        public int Marks { get; set; }
        public string Type { get; set; }
        public string correct { get; set; }
        public Level Level { get; set; }
        public List<string> Choices { get; set; }
        public virtual void Display()
        {
            Console.WriteLine($"Quis: {Header}");
            Console.WriteLine($"Type: {Type} | Marks: {Marks}");
        }
        public virtual int CheckAnswer()
        {
            return 0;
        }
    }
    public class TrueFalseQuestion : Question
    {
        public override void Display()
        {
            Console.WriteLine($"Quis: {Header}");
            Console.WriteLine($"Type: {Type} | Marks: {Marks}");
        }
        public override int CheckAnswer()
        {
            Console.WriteLine("[ 1 - True | 2 - False ]");
            Console.Write("Enter your answer: ");
            string answer = Console.ReadLine();
            if (answer == correct)
            {
                return Marks;
            }
            else return 0;
            
        }
    }
    public class ChooseOneQuestion : Question
    {
        public override void Display()
        {
            Console.WriteLine($"Quis: {Header}");
            Console.WriteLine($"Type: {Type} | Marks: {Marks}");
            for (int i = 0; i < Choices.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {Choices[i]}");
            }
        }
        public override int CheckAnswer()
        {
            Console.WriteLine("Enter you choice: ");
            string answer = Console.ReadLine();
            if (answer == correct)
            {
                return Marks;
            }
            else
            {
                return 0;
            }
        }
    }
    public class MultipleChoiceQuestion : Question
    {
        public override void Display()
        {
            Console.WriteLine($"Quis: {Header}");
            Console.WriteLine($"Type: {Type} | Marks: {Marks}");
            for (int i = 0; i < Choices.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {Choices[i]}");
            }
            
        }
        public override int CheckAnswer()
        {
            Console.WriteLine("Enter you choice: ");
            string answer = Console.ReadLine();
            if (answer == correct)
            {
                return Marks;
            }
            else
            {
                return 0;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            bool IsRunning = true;
            List<Question> EasyQs = new List<Question>();
            List<Question> MediumQs = new List<Question>();
            List<Question> HardQs = new List<Question>();
            do
            {
                Console.WriteLine("==============");
                Console.WriteLine("1 - Doctor mode");
                Console.WriteLine("2 - Student mode");
                Console.WriteLine("3 - Exit");
                Console.Write("Choose: ");
                int choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("==============");

                switch (choice)
                {
                    case 1: 
                        DoctorMode(EasyQs, MediumQs, HardQs);
                        break;

                    case 2: 
                        StudentMode(EasyQs, MediumQs, HardQs); 
                        break;

                    case 3:
                        IsRunning = false;
                        break;
                }

            } while (IsRunning);
        }
        public static void StudentMode(List<Question> EasyQs, List<Question> MediumQs, List<Question> HardQs)
        {
            Console.WriteLine("Exam type [ 1 - Practical | 2 - Final ]: ");
            int examType = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Level [ 1 - Easy | 2 - Medium | 3 - Hard ]: ");
            int lvlChoice = Convert.ToInt32(Console.ReadLine());

            List<Question> selectedList;
            if (lvlChoice == 1) selectedList = EasyQs;
            else if (lvlChoice == 2) selectedList = MediumQs;
            else selectedList = HardQs;

            int count;
            if (examType == 1) count = selectedList.Count / 2;
            else count = selectedList.Count;

            int totalScore = 0;
            int totalMarks = 0;

            for (int i = 0; i < count; i++)
            {
                selectedList[i].Display();
                totalScore += selectedList[i].CheckAnswer();
                totalMarks += selectedList[i].Marks;
            }

            Console.WriteLine($"Your Result: {totalScore} / {totalMarks}");
        }
        public static void DoctorMode(List<Question> EasyQs, List<Question> MediumQs, List<Question> HardQs)
        {
            Console.Write("Enter the number of quistions you want to add: ");
            int NoQs = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < NoQs; i++)
            {
                Console.Write("Select quistion type [ 1 - true/false | 2 - Choose one | 3 - MCQ ] : ");
                int QsChoice = Convert.ToInt32(Console.ReadLine());
                switch (QsChoice)
                {
                    case 1:

                        Question q = new TrueFalseQuestion();
                        q.Type = "T/F";
                        Console.WriteLine("Enter quistion Level [ 1 - Easy | 2 - Medium | 3 - Hard]: ");
                        int lvl = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter quistion Header: ");
                        q.Header = Console.ReadLine();
                        Console.WriteLine("Enter quistion Marks: ");
                        q.Marks = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter correct answer[ 1 - True | 2 - False ]: ");
                        q.correct = Console.ReadLine();

                        if (lvl == 1)
                        {
                            q.Level = Level.Easy;
                            EasyQs.Add(q);
                        }
                        else if (lvl == 2)
                        {
                            q.Level = Level.Medium;
                            MediumQs.Add(q);
                        }
                        else if (lvl == 3)
                        {
                            q.Level = Level.Hard;
                            HardQs.Add(q);
                        }
                        else Console.WriteLine("Wrong Choice!");

                        break;

                    case 2:

                        Question q2 = new ChooseOneQuestion();
                        q2.Type = "Choose";
                        Console.WriteLine("Enter quistion Level [ 1 - Easy | 2 - Medium | 3 - Hard]: ");
                        lvl = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter quistion Header: ");
                        q2.Header = Console.ReadLine();
                        Console.WriteLine("Enter 4 choices: ");
                        q2.Choices = new List<string>();
                        for (int j = 1; j <= 4; j++)
                        {
                            Console.Write($"Enter choice {j} : ");
                            string ch = Console.ReadLine();
                            q2.Choices.Add(ch);
                        }
                        Console.WriteLine("Enter quistion Marks: ");
                        q2.Marks = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter correct choice number: ");
                        q2.correct = Console.ReadLine();

                        if (lvl == 1)
                        {
                            q2.Level = Level.Easy;
                            EasyQs.Add(q2);
                        }
                        else if (lvl == 2)
                        {
                            q2.Level = Level.Medium;
                            MediumQs.Add(q2);
                        }
                        else if (lvl == 3)
                        {
                            q2.Level = Level.Hard;
                            HardQs.Add(q2);
                        }
                        else Console.WriteLine("Wrong Choice!");

                        break;

                    case 3:
                        Question q3 = new MultipleChoiceQuestion();
                        q3.Type = "MCQ";
                        Console.WriteLine("Enter quistion Level [ 1 - Easy | 2 - Medium | 3 - Hard]: ");
                        lvl = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter quistion Header: ");
                        q3.Header = Console.ReadLine();
                        Console.WriteLine("Enter 4 choices: ");
                        q3.Choices = new List<string>();
                        for (int k = 1; k <= 4; k++)
                        {
                            Console.Write($"Enter choice {k} : ");
                            string ch = Console.ReadLine();
                            q3.Choices.Add(ch);
                        }
                        Console.WriteLine("Enter quistion Marks: ");
                        q3.Marks = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter correct choices numbers (comma separated): ");
                        q3.correct = Console.ReadLine();

                        if (lvl == 1)
                        {
                            q3.Level = Level.Easy;
                            EasyQs.Add(q3);
                        }
                        else if (lvl == 2)
                        {
                            q3.Level = Level.Medium;
                            MediumQs.Add(q3);
                        }
                        else if (lvl == 3)
                        {
                            q3.Level = Level.Hard;
                            HardQs.Add(q3);
                        }
                        else Console.WriteLine("Wrong Choice!");

                        break;
                }
            }
        }
    }
}
