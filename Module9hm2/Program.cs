namespace Module9hm2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Task1:");
            EmployeeManager manager = new EmployeeManager();

            manager.AddEmployee("ivanov", "password123");
            manager.AddEmployee("petrov", "qwerty");
            manager.AddEmployee("sidorov", "123456");

            manager.DisplayAllEmployees();

            Console.WriteLine($"\nPassword for ivanov: {manager.GetPassword("ivanov")}");

            manager.UpdateEmployee("petrov", "newpassword");
            manager.RemoveEmployee("sidorov");

            manager.DisplayAllEmployees();
            Console.WriteLine("-----------------------------------");

            Console.WriteLine("Task2:");
            EnglishFrenchDictionary dict = new EnglishFrenchDictionary();

            dict.AddWord("hello", new List<string> { "bonjour", "salut" });
            dict.AddWord("house", new List<string> { "maison" });
            dict.AddWord("car", new List<string> { "voiture", "auto" });

            dict.DisplayAllWords();

            Console.WriteLine($"\nTranslation of 'hello': {string.Join(", ", dict.SearchTranslation("hello"))}");

            dict.UpdateTranslation("hello", "salut", "coucou");
            dict.RemoveTranslation("car", "auto");
            dict.UpdateWord("house", "home");

            dict.DisplayAllWords();
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Task3:");
            CafeQueue cafe = new CafeQueue(3); 

            cafe.CustomerArrives(new Customer("John"));
            cafe.CustomerArrives(new Customer("Mary"));
            cafe.CustomerArrives(new Customer("Peter"));
            cafe.CustomerArrives(new Customer("Helen"));

            cafe.DisplayQueueStatus();

            cafe.TableBecomesAvailable();

            cafe.CustomerArrives(new Customer("Reserved Customer", true, DateTime.Now.AddMinutes(-10)));

            cafe.DisplayQueueStatus();
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Task4:");
            StudentManagementSystem system = new StudentManagementSystem();

            var student1 = new Student("John Smith", "S001", "Group-1");
            var student2 = new Student("Peter Johnson", "S002", "Group-1");
            var student3 = new Student("Mary Brown", "S003", "Group-2");

            system.AddStudent(student1);
            system.AddStudent(student2);
            system.AddStudent(student3);


            var mathProgress = new CourseProgress("Mathematics", 85);
            mathProgress.CompleteTopic("Algebra", 10);
            mathProgress.CompleteTopic("Geometry", 15);
            mathProgress.CurrentTopic = "Trigonometry";

            var physicsProgress = new CourseProgress("Physics", 78);
            physicsProgress.CompleteTopic("Mechanics", 12);

            system.AddCourseToStudent(student1, mathProgress);
            system.AddCourseToStudent(student1, physicsProgress);
            system.AddCourseToStudent(student2, mathProgress);

            Console.WriteLine("\nStudents in Group-1:");
            foreach (var student in system.FindStudentsByGroup("Group-1"))
            {
                Console.WriteLine($" - {student}");
            }

            Console.WriteLine("\nStudents in Mathematics (score ≥ 80):");
            foreach (var student in system.FilterStudentsByScore("Mathematics", 80))
            {
                Console.WriteLine($" - {student}");
            }

            Console.WriteLine("\nStudent performance ranking:");
            var rankedStudents = system.GetStudentsSortedByPerfomance();
            foreach (var student in rankedStudents)
            {
                Console.WriteLine($" - {student.Key}: {student.Value} average score");
            }

            system.DisplayAllStudents();
        }
    }
}
