using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9hm2
{
    public class Student
    {
        public string FullName { get; set; }
        public string StudentId { get; set; }
        public string Group { get; set; }
        public Student(string fullName, string studentId, string group)
        {
            FullName = fullName;
            StudentId = studentId;
            Group = group;
        }
        public override string ToString()
        {
            return $"{FullName} (ID: {StudentId}, Group: {Group})";
        }

        public override bool Equals(object obj)
        {
            return obj is Student student && StudentId == student.StudentId;
        }
    }
    public class CourseProgress
    {
        public string CourseName { get; set; }
        public double CurrentScore { get; set; }
        public List<string> CompletedTopics { get; set; }
        public string CurrentTopic { get; set; }
        public CourseProgress(string courseName, double currentScore = 0)
        {
            CourseName = courseName;
            CurrentScore = currentScore;
            CompletedTopics = new List<string>();
            CurrentTopic = "";
        }

        public void CompleteTopic(string topic, double points = 0)
        {
            if (!CompletedTopics.Contains(topic))
            {
                CompletedTopics.Add(topic);
            }
            CurrentScore += points;
        }

        public override string ToString()
        {
            return $"{CourseName}: {CurrentScore} points, completed topics: {CompletedTopics.Count}, current: {CurrentTopic}";
        }
    }
    public class StudentManagementSystem
    {
        private Dictionary<Student, List<CourseProgress>> studentProgress;
        public StudentManagementSystem()
        {
            studentProgress = new Dictionary<Student, List<CourseProgress>>();
        }
        public void AddStudent(Student student)
        {
            if (!studentProgress.ContainsKey(student))
            {
                studentProgress[student] = new List<CourseProgress>();
                Console.WriteLine($"Student {student.FullName} added.");
            }
            else
            {
                Console.WriteLine($"Student {student.FullName} already exists.");
            }
        }
        public void UpdateStudent(Student student)
        {
            if (studentProgress.ContainsKey(student))
            {
                studentProgress[student] = studentProgress[student];
                Console.WriteLine($"Student {student.FullName} updated.");
            }
            else
            {
                Console.WriteLine($"Student {student.FullName} not found.");
            }
        }
        public void AddCourseToStudent(Student student, CourseProgress course)
        {
            if (studentProgress.ContainsKey(student))
            {
                studentProgress[student].Add(course);
                Console.WriteLine($"Course {course.CourseName} added to student {student.FullName}.");
            }
            else
            {
                Console.WriteLine($"Student {student.FullName} not found.");
            }
        }
        public List<Student> FindStudentsByGroup(string group)
        {
            return studentProgress.Keys.Where(s => s.Group == group).ToList();
        }
        public List<Student> FilterStudentsByScore(string courseName, double minScore)
        {
            return studentProgress
                .Where(kv => kv.Value.Any(c => c.CourseName == courseName && c.CurrentScore >= minScore))
                .Select(kv => kv.Key)
                .ToList();
        }
        public List<KeyValuePair<Student, double>> GetStudentsSortedByPerfomance()
        {
            return studentProgress
                .Select(kv => new KeyValuePair<Student, double>(kv.Key, kv.Value.Sum(c => c.CurrentScore)))
                .OrderByDescending(pair => pair.Value)
                .ToList();
        }
        public void DisplayAllStudents()
        {
            Console.WriteLine("\nStudent List:");
            foreach (var student in studentProgress.Keys)
            {
                Console.WriteLine(student);
                foreach (var course in studentProgress[student])
                {
                    Console.WriteLine($"  - {course}");
                }
            }
        }
    }
}
