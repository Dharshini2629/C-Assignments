//// 2.	Remove duplicate registrations with a HashSet and report the number removed; use ImmutableList or FrozenSet for the prerequisite course list.

//using System.Collections.Generic;
//using System.Collections.Immutable;
//class RegistrationManager
//{
//    static void Main(string[] args)
//    {
//        List<int> registrations = new List<int>
//        {
//            101, 102, 103, 101, 104, 102, 105, 106, 103
//        };
//        Console.WriteLine("ORIGINAL REGISTRATIONS");
//        foreach (int id in registrations)
//        {
//            Console.WriteLine(id);
//        }
//        HashSet<int> uniqueRegistrations = new HashSet<int>();

//        foreach (int id in registrations)
//        {
//            uniqueRegistrations.Add(id);
//        }
//        int removedCount = registrations.Count - uniqueRegistrations.Count;

//        Console.WriteLine("\nUNIQUE REGISTRATIONS");
//        foreach (int id in uniqueRegistrations)
//        {
//            Console.WriteLine(id);
//        }

//        Console.WriteLine("\nDuplicate registrations removed: " + removedCount);

//        ImmutableList<string> prerequisites =
//            ImmutableList.Create(
//                "C# Basics",
//                "Object-Oriented Programming",
//                "Collections in C#"
//            );

//        Console.WriteLine("\nPREREQUISITE COURSES");

//        foreach (string course in prerequisites)
//        {
//            Console.WriteLine(course);
//        }
//    }
//}
