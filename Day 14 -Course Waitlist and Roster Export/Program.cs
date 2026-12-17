#region Task 1
//1.	Implement the waitlist with PriorityQueue so that earlier registrations and senior learners are promoted first.

//using System.Collections.Generic;
//class Learner
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public int Age { get; set; }
//    public DateTime RegistrationTime { get; set; }
//    public Learner(int id, string name, int age, DateTime registrationTime)
//    {
//        Id = id;
//        Name = name;
//        Age = age;
//        RegistrationTime = registrationTime;
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        PriorityQueue<Learner, (int SeniorPriority, long RegistrationPriority)> waitlist
//            = new PriorityQueue<Learner, (int, long)>();

//        // Sample learners
//        Learner l1 = new Learner(1, "Dharsh", 25,
//            new DateTime(2026, 12, 1, 9, 0, 0));

//        Learner l2 = new Learner(2, "Laksh", 65,
//            new DateTime(2026, 12, 1, 10, 0, 0));

//        Learner l3 = new Learner(3, "Rocky", 45,
//            new DateTime(2026, 12, 1, 8, 0, 0));

//        Learner l4 = new Learner(4, "Jack", 70,
//            new DateTime(2026, 12, 1, 11, 0, 0));

//        // Add learners to waitlist
//        waitlist.Enqueue(l1, (l1.Age >= 60 ? 0 : 1,
//            l1.RegistrationTime.Ticks));

//        waitlist.Enqueue(l2, (l2.Age >= 60 ? 0 : 1,
//            l2.RegistrationTime.Ticks));

//        waitlist.Enqueue(l3, (l3.Age >= 60 ? 0 : 1,
//            l3.RegistrationTime.Ticks));

//        waitlist.Enqueue(l4, (l4.Age >= 60 ? 0 : 1,
//            l4.RegistrationTime.Ticks));

//        Console.WriteLine("COURSE WAITLIST");
//        while (waitlist.Count > 0)
//        {
//            Learner learner = waitlist.Dequeue();

//            Console.WriteLine(
//                $"ID: {learner.Id}, Name: {learner.Name}, Age: {learner.Age}");
//        }
//    }
//}

#endregion

