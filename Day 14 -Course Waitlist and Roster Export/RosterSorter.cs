// 3.	Sort the roster by course, score and name using a custom comparer; compare List<T>.Sort with LINQ OrderBy for stability.
//using System.Collections.Generic;
//using System.Linq;
//class Student
//{
//    public string Name { get; set; }
//    public string Course { get; set; }
//    public int Score { get; set; }
//    public Student(string name, string course, int score)
//    {
//        Name = name;
//        Course = course;
//        Score = score;
//    }
//}
//class StudentComparer : IComparer<Student>
//{
//    public int Compare(Student x, Student y)
//    {
//        // First sort by course
//        int result = string.Compare(
//            x.Course, y.Course, StringComparison.OrdinalIgnoreCase);

//        if (result != 0)
//            return result;

//        // Second sort by score (highest first)
//        result = y.Score.CompareTo(x.Score);

//        if (result != 0)
//            return result;

//        // Third sort by name (A-Z)
//        return string.Compare(
//            x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
//    }
//}
//class RosterSorter
//{
//    static void Main(string[] args)
//    {
//        List<Student> roster = new List<Student>
//        {
//            new Student("Arun", "C#", 85),
//            new Student("Priya", "Java", 90),
//            new Student("Rahul", "C#", 95),
//            new Student("Divya", "Java", 90),
//            new Student("Kumar", "Python", 80),
//            new Student("Anu", "C#", 85)
//        };

//        // Method 1: List.Sort() with custom comparer
//        List<Student> sortedRoster = new List<Student>(roster);
//        sortedRoster.Sort(new StudentComparer());

//        Console.WriteLine("SORTED USING LIST.SORT()");
//        foreach (Student s in sortedRoster)
//        {
//            Console.WriteLine(
//                $"{s.Course,-10} {s.Score,-5} {s.Name}");
//        }

//        // Method 2: LINQ OrderBy()
//        var linqSorted = roster
//            .OrderBy(s => s.Course, StringComparer.OrdinalIgnoreCase)
//            .ThenByDescending(s => s.Score)
//            .ThenBy(s => s.Name, StringComparer.OrdinalIgnoreCase);

//        Console.WriteLine("\nSORTED USING LINQ ORDERBY()");
//        foreach (Student s in linqSorted)
//        {
//            Console.WriteLine(
//                $"{s.Course,-10} {s.Score,-5} {s.Name}");
//        }

//        // Stability comparison
//        Console.WriteLine("\nSORTING STABILITY");
//        Console.WriteLine("List.Sort(): Not guaranteed to be stable.");
//        Console.WriteLine("LINQ OrderBy(): Stable sorting is guaranteed.");
//    }
//}
